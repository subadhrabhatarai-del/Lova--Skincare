using System;
using System.Collections.Generic;
using System.Web.SessionState;

// Adds a short session-based cooldown to repeated sign-in failures.
public static class AuthThrottle
{
    const int MaxFailures = 8;
    static readonly TimeSpan Cooldown = TimeSpan.FromMinutes(10);
    static readonly object IpLock = new object();
    static readonly Dictionary<string, IpAttempt> IpAttempts = new Dictionary<string, IpAttempt>(StringComparer.Ordinal);

    sealed class IpAttempt
    {
        public int Failures;
        public DateTime BlockedUntil;
        public DateTime LastSeen;
    }

    public static bool IsBlocked(HttpSessionState session, string ipAddress, out int secondsRemaining)
    {
        secondsRemaining = 0;
        if (session != null)
        {
            object untilValue = session["authLockoutUntil"];
            if (untilValue is DateTime)
            {
                TimeSpan left = (DateTime)untilValue - DateTime.UtcNow;
                if (left > TimeSpan.Zero)
                {
                    secondsRemaining = (int)Math.Ceiling(left.TotalSeconds);
                    return true;
                }
            }
            session.Remove("authLockoutUntil");
            session.Remove("authFails");
        }

        string key = NormalizeIp(ipAddress);
        lock (IpLock)
        {
            IpAttempt attempt;
            if (!IpAttempts.TryGetValue(key, out attempt)) return false;
            attempt.LastSeen = DateTime.UtcNow;
            TimeSpan remaining = attempt.BlockedUntil - DateTime.UtcNow;
            if (remaining <= TimeSpan.Zero)
            {
                if (attempt.BlockedUntil != DateTime.MinValue)
                {
                    attempt.Failures = 0;
                    attempt.BlockedUntil = DateTime.MinValue;
                }
                return false;
            }
            secondsRemaining = (int)Math.Ceiling(remaining.TotalSeconds);
            return true;
        }
    }

    public static void Failed(HttpSessionState session, string ipAddress)
    {
        DateTime now = DateTime.UtcNow;
        if (session != null)
        {
            int failures = session["authFails"] is int ? (int)session["authFails"] : 0;
            failures++;
            session["authFails"] = failures;
            if (failures >= MaxFailures) session["authLockoutUntil"] = now.Add(Cooldown);
        }

        lock (IpLock)
        {
            string key = NormalizeIp(ipAddress);
            IpAttempt attempt;
            if (!IpAttempts.TryGetValue(key, out attempt))
            {
                attempt = new IpAttempt();
                IpAttempts[key] = attempt;
            }
            if (attempt.BlockedUntil <= now) attempt.Failures++;
            if (attempt.Failures >= MaxFailures) attempt.BlockedUntil = now.Add(Cooldown);
            attempt.LastSeen = now;
            PruneIpAttempts(now);
        }
    }

    public static void Succeeded(HttpSessionState session, string ipAddress)
    {
        if (session != null)
        {
            session.Remove("authFails");
            session.Remove("authLockoutUntil");
        }
        lock (IpLock)
        {
            IpAttempt attempt;
            if (IpAttempts.TryGetValue(NormalizeIp(ipAddress), out attempt) && attempt.BlockedUntil <= DateTime.UtcNow)
                IpAttempts.Remove(NormalizeIp(ipAddress));
        }
    }

    static string NormalizeIp(string ipAddress)
    {
        return string.IsNullOrWhiteSpace(ipAddress) ? "unknown" : ipAddress.Trim();
    }

    static void PruneIpAttempts(DateTime now)
    {
        if (IpAttempts.Count < 4096) return;
        List<string> expired = new List<string>();
        foreach (KeyValuePair<string, IpAttempt> entry in IpAttempts)
            if (entry.Value.LastSeen < now.Subtract(TimeSpan.FromMinutes(30))) expired.Add(entry.Key);
        foreach (string key in expired) IpAttempts.Remove(key);
        while (IpAttempts.Count > 4096)
        {
            string oldestKey = null;
            DateTime oldest = DateTime.MaxValue;
            foreach (KeyValuePair<string, IpAttempt> entry in IpAttempts)
                if (entry.Value.LastSeen < oldest) { oldest = entry.Value.LastSeen; oldestKey = entry.Key; }
            if (oldestKey == null) break;
            IpAttempts.Remove(oldestKey);
        }
    }
}
