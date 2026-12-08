using System.Collections.Generic;
using System.Web.SessionState;

public static class CartService
{
    const string SessionKey = "LovaCart";
    public const int MaxQuantityPerProduct = 10;

    public static Dictionary<int, int> GetItems(HttpSessionState session)
    {
        Dictionary<int, int> items = session[SessionKey] as Dictionary<int, int>;
        if (items == null)
        {
            items = new Dictionary<int, int>();
            session[SessionKey] = items;
        }
        return items;
    }

    public static int GetItemCount(HttpSessionState session)
    {
        int count = 0;
        foreach (int quantity in GetItems(session).Values) count += quantity;
        return count;
    }

    public static void Add(HttpSessionState session, int productId)
    {
        if (productId <= 0) return;
        Dictionary<int, int> items = GetItems(session);
        int quantity;
        items.TryGetValue(productId, out quantity);
        if (quantity < MaxQuantityPerProduct) items[productId] = quantity + 1;
    }

    public static void ChangeQuantity(HttpSessionState session, int productId, int quantity)
    {
        if (productId <= 0) return;
        Dictionary<int, int> items = GetItems(session);
        if (quantity <= 0) items.Remove(productId);
        else items[productId] = quantity > MaxQuantityPerProduct ? MaxQuantityPerProduct : quantity;
    }

    public static void Remove(HttpSessionState session, int productId)
    {
        if (productId > 0) GetItems(session).Remove(productId);
    }

    public static void Clear(HttpSessionState session)
    {
        session.Remove(SessionKey);
    }
}
