using System.Text.Json;

namespace TechStore.Models;

// допоміжний клас для кошика: словник «номер товару – кількість» зберігається в сесії у вигляді json
public static class CartSession
{
    // ключ, під яким кошик лежить у сесії
    private const string Key = "cart";

    // читає кошик із сесії; якщо його ще немає, повертає порожній словник
    public static Dictionary<int, int> Get(ISession session)
    {
        var json = session.GetString(Key);
        if (string.IsNullOrEmpty(json)) return new Dictionary<int, int>();

        return JsonSerializer.Deserialize<Dictionary<int, int>>(json) ?? new Dictionary<int, int>();
    }

    // записує кошик у сесію; порожній кошик видаляємо повністю
    public static void Save(ISession session, Dictionary<int, int> cart)
    {
        if (cart.Count == 0)
        {
            session.Remove(Key);
            return;
        }

        session.SetString(Key, JsonSerializer.Serialize(cart));
    }

    // очищає кошик
    public static void Clear(ISession session) => session.Remove(Key);

    // загальна кількість одиниць товару в кошику (для лічильника в меню)
    public static int Count(ISession session) => Get(session).Values.Sum();
}
