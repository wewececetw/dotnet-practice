# 第 4 課：EF Core

## 1. `Add()` 與 `SaveChanges()`

```csharp
db.Orders.Add(new Order { Amount = amount });
db.SaveChanges();
return Ok(db.Orders.ToList());
```

| 動作 | 資料在哪 | Laravel 對照 |
|---|---|---|
| `Add()` | 記憶體（`DbContext` 記著） | `$order->amount = 500;` |
| `SaveChanges()` | 資料庫 | `$order->save();` |

沒寫 `SaveChanges()` 時，從空的資料表查出來是 `[]`。

**面試版：** `Add()` 只是讓 `DbContext` 記住這筆要新增，呼叫 `SaveChanges()` 才會真的送出 `INSERT`。

**我卡過的地方：** 一開始把順序講反，以為 `SaveChanges()` 才放進記憶體。

## 2. 修改資料與 Change Tracking

```csharp
var order = db.Orders.First(o => o.Id == id);
order.Amount = amount;
db.SaveChanges();
return Ok(order);
```

| `SaveChanges()` | PUT 回傳 | 資料庫 |
|---|---|---|
| 有寫 | 新金額 | 新金額 |
| 沒寫 | 新金額 | 舊金額 |

**Laravel 對照：** Eloquent 由每個 model 記住原值（`isDirty()`），EF Core 由 `DbContext` 統一記。

**面試版：** 查出來的資料會被 `DbContext` 追蹤。改屬性後呼叫 `SaveChanges()`，EF Core 會比對差異並送出 `UPDATE`，不用呼叫 `Update()`。

**我卡過的地方：** 改了程式，結果卻還是舊的，因為忘了重新啟動。C# 要重新編譯、啟動才會生效。

## 3. `AsNoTracking()`

把 4 號訂單從 500 改成 650，兩種寫法都有呼叫 `SaveChanges()`：

| 查詢寫法 | PUT 回傳 | 資料庫 |
|---|---|---|
| `db.Orders.AsNoTracking().First(...)` | 650 | 500 |
| `db.Orders.First(...)` | 650 | 650 |

**面試版：** `AsNoTracking()` 查出來的資料不會被追蹤，比較省記憶體，適合列表頁這種只讀查詢。要修改資料就不能用，`SaveChanges()` 不會更新，也不會報錯。

**我卡過的地方：** 以為 `AsNoTracking()` 是不存進記憶體。其實資料還在記憶體裡，只是 `DbContext` 沒有追蹤，所以不會走到存進資料庫那一步。

## 4. 關聯與 `Include()`

```csharp
var orders = db.Orders.Include(o => o.Customer).ToList();
```

| 寫法 | `customer` |
|---|---|
| 沒寫 `Include()` | `null` |
| 有寫 `Include()` | `{"id":1,"name":"Ming"}` |

**Laravel 對照：** `Order::with('customer')->get()`。忘了寫時，Laravel 會每張訂單各查一次（N+1），EF Core 預設不會幫忙查，直接是 `null`。

**面試版：** N+1 是先查 1 次列表，再為 N 筆資料各查 1 次關聯。EF Core 用 `Include()` 把關聯一起查回來，就能避免。

**我卡過的地方：** 以為忘了寫 `with()` 會 join 出好幾筆，其實是一直重複查資料庫。
