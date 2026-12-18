# dotnet_asp_core_htmx_study1

## 概要

ASP.NET Core の空のプロジェクトから、htmx を使ったカウンターページの作成まで順に試す

* 技術スタック：ASP.NET Core (.NET 10) + Razor Pages (SSR) + htmx v4
* フロントエンド：HTML/CSS を基本とし、JavaScript と外部ライブラリへの依存を最小限にする
* バックエンド：C# の静的型付けを最大限に活用し、厳格な型チェックを行う
* アーキテクチャ：サーバーサイドを中心とし、クライアント側の状態管理を極力排除する
* 開発方針：必要最小限の構成から始め、必要になった機能だけを追加する

### 参照

htmx v4   
https://four.htmx.org/  
> htmx は、HTML 属性を追加するだけで、非同期 HTTP 通信やページの部分更新を実現できる軽量な JavaScript ライブラリです。
サーバーが返す HTML を直接画面に反映するため、独自の JavaScript やクライアント側の状態管理を最小限に抑えられます。

## 詳細

### 環境

* VSCode
* 拡張機能「C#」※ms-dotnettools.csharp
* .NET 10 SDK

```sh
> dotnet --version
10.0.405
```

### プロジェクト作成

```sh
dotnet new globaljson --sdk-version 10.0.405 --roll-forward latestFeature
dotnet new gitignore
dotnet new web --no-https
```

### とりあえずそのまま実行


Program.cs
```cs
var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", () => "Hello World!");

app.Run();
```

```sh
dotnet run
```

![alt text](docs/images/2026-12-16T02-52-16-607Z.png)

### 最小限の Razor Pages に改造

Program.cs を変更
```cs
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddRazorPages();
var app = builder.Build();

app.MapRazorPages();

app.Run();
```

Pages/Index.cshtml を追加
```html
@page

<h1>Hello World</h1>
```

```sh
dotnet run
```

![alt text](docs/images/2026-12-16T02-55-44-206Z.png)

### htmx を導入

htmx をダウンロード
```sh
New-Item -ItemType Directory -Force wwwroot/js
curl.exe -fL "https://cdn.jsdelivr.net/npm/htmx.org@4.0.2/dist/htmx.min.js" -o wwwroot/js/htmx.min.js
curl.exe -fL "https://raw.githubusercontent.com/bigskysoftware/htmx/v4.0.2/LICENSE" -o wwwroot/js/htmx.LICENSE.txt
```

Program.cs を変更
```cs
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();

var app = builder.Build();

app.MapStaticAssets();
app.MapRazorPages();

app.MapGet("/hello", () =>
    Results.Content("<p>Hello, htmx!</p>", "text/html"));

app.Run();
```

Pages/Index.cshtml を変更
```html
@page
<!DOCTYPE html>
<html lang="ja">
<head>
    <meta charset="utf-8">
    <title>Hello htmx</title>
    <script src="/js/htmx.min.js"></script>
</head>
<body>
    <h1>Hello World</h1>

    <button hx-get="/hello" hx-target="#result">
        クリック
    </button>

    <div id="result"></div>
</body>
</html>
```

```sh
dotnet run
```

![alt text](docs/images/2026-12-16T03-01-40-169Z.png)

![alt text](docs/images/2026-12-16T03-05-01-728Z.png)

### カウンターページを追加してみる

Pages/Counter.cshtml を追加
```html
@page
@model MyApp.Pages.CounterModel

<!DOCTYPE html>
<html lang="ja">
<head>
    <meta charset="utf-8">
    <title>Counter</title>
    <script src="/js/htmx.min.js"></script>
</head>
<body>
    <h1>Counter</h1>

    <form id="counter"
          hx-post="?handler=Increment"
          hx-target="this"
          hx-select="#counter"
          hx-swap="outerHTML">

        @Html.AntiForgeryToken()

        <input type="hidden" name="count" value="@Model.Count">

        <p>Current count: @Model.Count</p>

        <button type="submit">Click me</button>
    </form>
</body>
</html>
```

Pages/Counter.cshtml.cs を追加
```cs
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace MyApp.Pages;

public class CounterModel : PageModel
{
    [BindProperty]
    public int Count { get; set; }

    public void OnPostIncrement()
    {
        Count++;
    }
}
```

```sh
dotnet run
```

![alt text](docs/images/2026-12-16T03-11-30-652Z.png)

### HTML の共通部分を集約

Pages/Shared/_Layout.cshtml を追加
```html
<!DOCTYPE html>
<html lang="ja">
<head>
    <meta charset="utf-8">
    <meta name="viewport" content="width=device-width, initial-scale=1">
    <title>@ViewData["Title"]</title>
    <script src="/js/htmx.min.js"></script>
</head>
<body>
    @RenderBody()
</body>
</html>
```

Pages/_ViewStart.cshtml を追加
```html
@{
    Layout = "_Layout";
}
```

Pages/Index.cshtml を変更
```html
@page
@{
    ViewData["Title"] = "Home";
}

<a href="/counter">Counter</a>

<h1>Hello World</h1>

<button hx-get="/hello" hx-target="#result">
    クリック
</button>

<div id="result"></div>
```

Pages/Counter.cshtml を変更
```html
@page
@model MyApp.Pages.CounterModel
@{
    ViewData["Title"] = "Counter";
}

<a href="/">Home</a>

<h1>Counter</h1>

<form id="counter"
      hx-post="?handler=Increment"
      hx-target="this"
      hx-select="#counter"
      hx-swap="outerHTML">

    @Html.AntiForgeryToken()

    <input type="hidden" name="count" value="@Model.Count">

    <p>Current count: @Model.Count</p>

    <button type="submit">Click me</button>
</form>
```

```sh
dotnet run
```

![alt text](docs/images/2026-12-16T03-22-54-634Z.png)

![alt text](docs/images/2026-12-16T03-23-12-825Z.png)

![alt text](docs/images/2026-12-16T03-23-25-280Z.png)

![alt text](docs/images/2026-12-16T03-23-34-786Z.png)

