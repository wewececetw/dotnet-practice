# 第 2 課：ASP.NET Core Web API

## 1. Controller 與 Route

class 上的 `[Route]` 加方法上的 `[HttpGet]`，接起來就是完整網址。

```csharp
[ApiController]
[Route("api/orders")]
public class OrdersController : ControllerBase
{
    [HttpGet("{id}/status")]
    public IActionResult Show(int id) => Ok(new { id, status = "paid" });
}
```

| 網址 | 結果 |
|---|---|
| `/api/orders/5` | 404 |
| `/api/orders/5/status` | `{"id":5,"status":"paid"}` |

**Laravel 對照：** `Route::get('/orders/{id}/status', [OrdersController::class, 'show']);`

**我卡過的地方：** 把 `Ok(...)` 寫成 `Ok{...}`，出現 CS1002。呼叫方法用 `( )`，`new { }` 才用大括號。

## 2. 請求驗證

```csharp
public class CreateOrderRequest
{
    [Range(1, 100000)]
    public int Amount { get; set; }
}

[HttpPost]
public IActionResult Store(CreateOrderRequest request)
{
    return Ok(new { amount = request.Amount });
}
```

| 送出 | 結果 |
|---|---|
| `{"amount":0}` | 400，`Store` 不會執行 |
| `{"amount":500}` | 200，`{"amount":500}` |

**Laravel 對照：** FormRequest 的 `rules()`。Laravel API 驗證失敗回 422，.NET 預設回 400。

**面試版：** 規則貼在 DTO 欄位上，`[ApiController]` 會自動檢查，不合格就回 400，不會進到我的方法。

**我卡過的地方：** `[Range]` 只是規則，真正負責擋的是 `[ApiController]`。
