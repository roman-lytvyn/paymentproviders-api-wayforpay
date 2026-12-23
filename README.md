# WayForPay API client for .NET

[![pipeline status](https://img.shields.io/gitlab/pipeline-status/payments%2Fapi%2Fwayforpay?gitlab_url=https%3A%2F%2Fgit.lytvyn.org&branch=main)](https://git.lytvyn.org/payments/api/wayforpay/-/pipelines)
[![coverage](https://img.shields.io/gitlab/pipeline-coverage/payments%2Fapi%2Fwayforpay?gitlab_url=https%3A%2F%2Fgit.lytvyn.org&branch=main)](https://git.lytvyn.org/payments/api/wayforpay/-/pipelines)
[![endpoints](https://img.shields.io/endpoint?url=https%3A%2F%2Fgit.lytvyn.org%2Fapi%2Fv4%2Fprojects%2Fpayments%252Fapi%252Fwayforpay%2Fjobs%2Fartifacts%2Fmain%2Fraw%2FTestResults%2Fendpoints.json%3Fjob%3Dintegration-tests)](https://git.lytvyn.org/payments/api/wayforpay/-/jobs/artifacts/main/raw/TestResults/endpoints.txt?job=integration-tests)
[![NuGet version](https://img.shields.io/nuget/v/PaymentProviders.Api.WayForPay)](https://www.nuget.org/packages/PaymentProviders.Api.WayForPay)
[![NuGet downloads](https://img.shields.io/nuget/dt/PaymentProviders.Api.WayForPay)](https://www.nuget.org/packages/PaymentProviders.Api.WayForPay)
[![license: MIT](https://img.shields.io/badge/license-MIT-blue)](https://git.lytvyn.org/payments/api/wayforpay/-/blob/main/LICENSE)

A typed client for the [WayForPay API](https://wiki.wayforpay.com/en): payment pages, card charges, holds, refunds,
invoices, regular payments, payouts and payment notifications.

- **Two values to start.** Give it your merchant account and secret key; requests are signed for you.
- **No exceptions for API errors.** Every call returns a response that holds either the result or WayForPay's error.
- **Runs almost anywhere.** Targets `netstandard2.0` and `net10.0`.

## Installation

```shell
dotnet add package PaymentProviders.Api.WayForPay
```

## Quick start

Take the merchant login (`merchantAccount`) and the secret key from the Merchant details of your store in the
[WayForPay merchant cabinet](https://m.wayforpay.com) (the secret key is hidden until you reveal it), then create a link
to a payment page.

```csharp
using PaymentProviders.Api.WayForPay;
using PaymentProviders.Api.WayForPay.Models;

var wayforpay = WayForPayApiClient.Create(merchantAccount, secretKey);

var link = await wayforpay.Checkout.CreatePaymentLinkAsync(new WayForPayPurchaseRequest
{
    MerchantDomainName = "shop.example.com",
    OrderReference = orderId,
    Amount = 100.50m,
    Currency = "UAH",
    Products = { new WayForPayProduct("Mug", 100.50m) }
});

if (link.IsSuccess)
    Console.WriteLine($"Send the customer to {link.Value!.Url}");
```

There is one address for testing and for real payments. For testing use the merchant account and secret key from
WayForPay's [test merchant](https://wiki.wayforpay.com/en/view/852472) page.

## Common tasks

Amounts are in units of the currency, so `100.50m` is 100 hryvnias and 50 kopiyoks.

### Post the customer to the payment page

Instead of asking for a link you can render a form that opens the payment page. Nothing is sent from your server.

```csharp
var form = wayforpay.Checkout.CreatePaymentForm(new WayForPayPurchaseRequest
{
    MerchantDomainName = "shop.example.com",
    OrderReference = orderId,
    Amount = 100.50m,
    Products = { new WayForPayProduct("Mug", 100.50m) },
    ReturnUrl = "https://shop.example.com/thanks",
    ServiceUrl = "https://shop.example.com/wayforpay"
});

var html = form.ToHtmlPage();
```

### Charge a card or a saved token

Send either a `Card` or the `RecToken` of an earlier payment. Taking card numbers on your server puts it in scope of
card data security rules.

```csharp
var payment = await wayforpay.Payments.ChargeAsync(new WayForPayChargeRequest
{
    MerchantDomainName = "shop.example.com",
    OrderReference = orderId,
    Amount = 100.50m,
    Products = { new WayForPayProduct("Mug", 100.50m) },
    RecToken = recToken,
    Client = new WayForPayClientInfo { FirstName = "Jane", LastName = "Doe", Email = "jane.doe@example.com" }
});
```

When the card asks for 3-D Secure, the call succeeds and `Value.D3AcsUrl` is set. Post `PaReq` (`Value.D3Pareq`),
`MD` (`Value.D3Md`) and your `TermUrl` to that address, then finish with what the bank posts back:

```csharp
var completed = await wayforpay.Payments.Complete3DsAsync(authTicket, md, pares);
```

### Hold an amount and take it later

Set `MerchantTransactionType` to `WayForPayTransactionTypes.Auth` on the charge, then settle it:

```csharp
var settled = await wayforpay.Payments.SettleAsync(orderId, 100.50m);
```

### Refund or release a payment

```csharp
var refund = await wayforpay.Payments.RefundAsync(orderId, 100.50m, "Returned goods");
```

### Ask what happened to a payment

```csharp
var status = await wayforpay.Payments.GetStatusAsync(orderId);

if (status.IsSuccess && status.Value!.TransactionStatus == WayForPayTransactionStatuses.Approved)
{
    // the payment went through
}
```

### Send an invoice

```csharp
var invoice = await wayforpay.Invoices.CreateAsync(new WayForPayInvoiceRequest
{
    MerchantDomainName = "shop.example.com",
    OrderReference = orderId,
    Amount = 100.50m,
    Products = { new WayForPayProduct("Mug", 100.50m) }
});

if (invoice.IsSuccess)
    Console.WriteLine(invoice.Value!.InvoiceUrl);
```

### Manage a regular payment

A regular payment starts with a purchase that has a `Regular` schedule. Managing it needs the merchant password:

```csharp
var withPassword = new WayForPayApiClient(new WayForPayApiSettings
{
    MerchantAccount = merchantAccount,
    SecretKey = secretKey,
    MerchantPassword = merchantPassword
});

await withPassword.RegularPayments.SuspendAsync(orderId);
```

### List transactions

```csharp
var list = await wayforpay.Payments.ListAsync(DateTimeOffset.UtcNow.AddDays(-30), DateTimeOffset.UtcNow);

if (list.IsSuccess)
    foreach (var item in list.Value!.TransactionList)
        Console.WriteLine($"{item.OrderReference} {item.TransactionStatus} {item.Amount} {item.Currency}");
```

`Payouts` sends money to a card or a bank account, and `Accounts` manages stores and partners and reads the balance.

## Handling responses

Calls return `WayForPayResponse<T>`.

| Member | Meaning |
|---|---|
| `IsSuccess` | `true` when WayForPay accepted the request |
| `StatusCode` | HTTP status code of the answer |
| `Value` | the answer; also set for a declined payment |
| `Error` | what went wrong, `null` when the call succeeded |

`Error` holds WayForPay's reason `Code` and `Message`. `GetStatusAsync` succeeds whenever WayForPay reports a status,
so a declined payment is read from `Value.TransactionStatus`.

```csharp
var response = await wayforpay.Payments.RefundAsync(orderId, 100.50m, "Returned goods");

if (!response.IsSuccess)
{
    if (response.Error!.InvalidSignature)
        Console.WriteLine("The answer is not proven to come from WayForPay: ask for the status before repeating.");
    else
        Console.WriteLine($"{response.Error.Code} {response.Error.Message}");
}
```

Answers about payments have their signature checked. Answers about invoices, transaction lists, currency rates and
payouts to a bank account do not.

## Cancellation and client settings

Every call that talks to WayForPay takes an optional `CancellationToken`:

```csharp
using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(5));

var status = await wayforpay.Payments.GetStatusAsync(orderId, timeout.Token);
```

The request timeout is a setting. The third argument of the constructor takes your own `HttpMessageHandler`, for
example for a proxy:

```csharp
var client = new WayForPayApiClient(new WayForPayApiSettings
{
    MerchantAccount = merchantAccount,
    SecretKey = secretKey,
    Timeout = TimeSpan.FromSeconds(30)
}, innerHandler: new HttpClientHandler { Proxy = proxy });
```

## Webhooks

WayForPay posts the result of a payment to the `ServiceUrl` of the order. Check the notification before trusting it,
and answer with the signed confirmation, otherwise it is sent again:

```csharp
using PaymentProviders.Api.WayForPay.Webhooks;

var notifications = new WayForPayNotifications(merchantAccount, secretKey);

app.MapPost("/wayforpay", async (HttpRequest request) =>
{
    var body = await new StreamReader(request.Body).ReadToEndAsync();

    if (!notifications.Verify(body))
        return Results.BadRequest();

    var payment = WayForPayNotifications.Parse(body);
    if (payment.TransactionStatus == WayForPayTransactionStatuses.Approved)
    {
        // handle the payment
    }

    return Results.Content(notifications.Accept(payment.OrderReference!), "application/json");
});
```

## Logging

Implement [`IApiLogger`](https://git.lytvyn.org/payments/api/core/-/blob/main/PaymentProviders.Api.Core/IApiLogger.cs)
to see every request and response:

```csharp
using PaymentProviders.Api.Core;

public class ConsoleApiLogger : IApiLogger
{
    public Task LogAsync(ApiLogItem item)
    {
        Console.WriteLine($"{item.Request?.Method} {item.Request?.Uri} -> {(int?)item.Response?.StatusCode} in {item.Duration.TotalMilliseconds:F0} ms");
        return Task.CompletedTask;
    }
}
```

```csharp
var logged = new WayForPayApiClient(
    new WayForPayApiSettings { MerchantAccount = merchantAccount, SecretKey = secretKey }, new ConsoleApiLogger());
```

> **Careful:** bodies contain card numbers, tokens, personal data and, for regular payments, your merchant password.
> Do not write them to logs as they are.

## Running the tests

The unit tests need no WayForPay account:

```
dotnet test PaymentProviders.Api.WayForPay.UnitTests
```

The integration tests call the WayForPay API with a test merchant. Provide its login and secret key through the
WAYFORPAY_MERCHANT_ACCOUNT and WAYFORPAY_SECRET_KEY environment variables (or a JSON file with merchantAccount and
secretKey members, named by WAYFORPAY_KEY_FILE) and run:

```
dotnet test PaymentProviders.Api.WayForPay.IntegrationTests
```

Without a merchant these tests are skipped. The webhook test additionally needs WEBHOOK_INBOX_URL and
WEBHOOK_INBOX_TOKEN: it charges the test card with a serviceUrl that points at a public inbox, waits for the real
notification and checks its signature.

Every operation of the client is called, or listed with the reason in SandboxLimits.cs; the run writes
endpoints.txt with one line per operation, and the endpoints badge above is built from it.

## License

[MIT](https://git.lytvyn.org/payments/api/wayforpay/-/blob/main/LICENSE)
