# 第 1 課：C# 基礎語法

## 1. `var` 與強型別

`var` 會照第一次給的值固定型別，之後不能換。

```csharp
var price = 500;
price = "免費";   // 編譯失敗 CS0029：string 不能轉成 int
price = 300;      // 可以
```

**Laravel 對照：** PHP 的 `$price = "免費";` 會放行，C# 在編譯時就擋下來。

**面試版：** `var` 可以用在各種型別，但編譯器會看第一次給的值，把型別固定下來。之後塞不同型別，編譯就不會過，所以 C# 還是強型別。

## 2. `int?` 與 `??`

```csharp
public IActionResult Show(int id, int? discount)
{
    int total = 500 - (discount ?? 0);
    return Ok(new { id, total });
}
```

| 網址 | 結果 |
|---|---|
| `/api/orders/5` | `{"id":5,"total":500}` |
| `/api/orders/5?discount=100` | `{"id":5,"total":400}` |

- 沒寫 `??`：編譯失敗 CS0266，`int?` 不能直接放進 `int`。
- 漏掉括號寫成 `500 - discount ?? 0`：沒帶折扣時 `total` 變成 0，因為會先算減法。

**面試版：** `int` 不能是 null，`int?` 可以。值可能為空時用 `int?`，要計算時再用 `??` 補預設值。

**我卡過的地方：** `??` 給的是「備用值」，不是「初始值」，左邊是 null 才會用到。

## 3. LINQ 延遲執行

```csharp
var amounts = new List<int> { 50, 200 };
var query = amounts.Where(x => x > 100);
amounts.Add(300);
return Ok(query);
```

| `.ToList()` 加在哪 | 結果 |
|---|---|
| 沒加 | `[200,300]` |
| 加在 `Where(...)` 後面 | `[200]` |
| 加在最後 `Ok(query.ToList())` | `[200,300]` |

**Laravel 對照：** `Where` 像還在組查詢，`ToList()` 像 `->get()`。

**面試版：** LINQ 是延遲執行，`Where` 只是先寫好條件，呼叫 `ToList()` 或跑 `foreach` 時才真的執行。

**我卡過的地方：** 以為有沒有加 `ToList()` 結果都一樣，其實是檔案裡還沒加到。
