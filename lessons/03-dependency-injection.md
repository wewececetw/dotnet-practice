# 第 3 課：DI 依賴注入

## 1. 為什麼用 DI

Controller 只說「我需要能付款的服務」，由系統送進來，不自己 `new`。

```csharp
// Program.cs
builder.Services.AddScoped<IPaymentService, FakePaymentService>();

// OrdersController.cs
private readonly IPaymentService _payment;
public OrdersController(IPaymentService payment)
{
    _payment = payment;
}
```

| 狀況 | 結果 |
|---|---|
| 沒登記 | 500，`Unable to resolve service for type 'IPaymentService'` |
| 有登記 | 200，`{"message":"paid 500"}` |

**Laravel 對照：** `$this->app->scoped(PaymentInterface::class, FakePayment::class);`

**面試版：** Controller 只依賴介面。換金流時，我新增一個實作同介面的 class，再改 `Program.cs` 的登記，Controller 不用改。

## 2. 三種生命週期

| .NET | 多久換新的 | 用途 | 記法 |
|---|---|---|---|
| `AddTransient` | 每次要都給新的 | 不記任何資料的小工具 | 免洗筷 |
| `AddScoped` | 每個請求一個，請求內共用 | `DbContext` | 一桌一壺茶 |
| `AddSingleton` | 整個程式共用，直到重啟 | 設定、快取 | 整間店的冷氣 |

### 實驗 A：計數器

```csharp
private int _count = 0;
public string Pay(int amount) => $"paid {amount}, count {++_count}";
```

連送 3 個請求，`AddSingleton` 是 1、2、3；`AddScoped` 是 1、1、1。

### 實驗 B：購物籃

```csharp
private readonly List<int> _cart = new();
public string Pay(int amount) { _cart.Add(amount); return $"save: {string.Join(",", _cart)}"; }
```

客人 A 送 999，客人 B 送 100，看 B 的結果：

| 登記方式 | B 的結果 |
|---|---|
| `AddScoped` | `save: 100` |
| `AddSingleton` | `save: 999,100` |

**面試版：** `DbContext` 會記住還沒存的修改。用 Singleton 的話，所有請求共用同一個，B 存檔時會把 A 改到一半的資料也存進去，所以要用 Scoped。

**我卡過的地方：** 一開始以為資料庫要用 Singleton。資料庫是共用的，但 `DbContext` 不是資料庫，它比較像每個請求自己的購物籃。
