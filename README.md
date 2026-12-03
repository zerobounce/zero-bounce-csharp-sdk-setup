## Zero Bounce C# SDK
This SDK contains methods for interacting easily with the ZeroBounce API.
More information about ZeroBounce can be found in the [official documentation](https://www.zerobounce.net/docs/).


## Security

- Keep API keys on a trusted server. Do not embed them in mobile apps or browser JavaScript that untrusted users can inspect.
- Custom API base URLs (when supported) must use `https://`. Do not pass end-user-controlled hosts into those settings.
- Request URLs include `api_key` as a query parameter (ZeroBounce API contract). Do not log full request URLs or enable payload debug logging in production.

## INSTALLATION
You can install by searching for `ZeroBounce.SDK` in the NuGet Package Manager, or run:
```bash
dotnet add package ZeroBounce.SDK
```

From the Visual Studio Package Manager Console:
```powershell
Install-Package ZeroBounce.SDK
```

## Requirements

The package targets .NET Standard 2.0, so it runs on .NET Framework 4.6.1 or later
(4.7.2 or later recommended), .NET Core 2.0 or later, and .NET 5 or later. Its only
dependency is `Newtonsoft.Json` 13.0.4. The package includes XML documentation for
IntelliSense.

## USAGE
Import the SDK, and the namespaces the examples below use:
```c#
using System;
using System.Collections.Generic;
using System.Diagnostics;    // Debug.WriteLine in the examples below
using Newtonsoft.Json.Linq;  // JObject / JToken results of the newer endpoints
using ZeroBounceSDK;
```

Initialize the wrapper with your API key and preferred API base URL:
```c# 
ZeroBounce.Instance.Initialize("<YOUR_API_KEY>", ZBApiURL.ApiDefaultURL);
```

You can also use a custom base URL (e.g. for testing). Trailing slashes are removed automatically:
```c#
ZeroBounce.Instance.Initialize("<YOUR_API_KEY>", "https://api.zerobounce.net/v2");
```

**Note:** `Initialize` throws `ZBClientException` if the API key is null or whitespace, or contains whitespace, control, invisible (zero-width) or non-ASCII characters anywhere, or if a custom base URL is not a well-formed `https://` URL with a host. Nothing is stored when it throws. Other client-side validations (e.g. empty `email_batch`, empty `file_id`, or using both `domain` and `company_name` together in Email Finder/Domain Search) are reported via the failure callback.

### Callbacks and threads

Every method is synchronous: it returns after the request has finished and one of
its two callbacks has run, on the thread that called it. Calling it from a UI
thread (WPF, WinForms, MAUI) is safe, but blocks that thread for the length of the
request; wrap the call in `Task.Run` to keep the UI responsive. An exception thrown
by your own callback propagates to the caller unchanged; it is never passed to the
failure callback or recorded in `LastApiError`.

### Response types and enums
- **ZBConfidence** – Used in Email Finder and Domain Search for confidence levels: `High`, `Medium`, `Low`, `Unknown`, `Undetermined`. Exposed on `ZBEmailFinderResponse.EmailConfidence`, `ZBDomainSearchResponse.Confidence`, and `ZBDomainFormat.Confidence`.
- Booleans in responses are read strictly: `true`/`false`, `"true"`/`"false"`, `1`/`0` and `"1"`/`"0"`. Any other value is a failure ("ZeroBounce returned an invalid boolean for free_email").
- **ZBValidateStatus** / **ZBValidateSubStatus** – Validation result status and sub-status. Used on `ZBValidateResponse` and on each `ZBValidateBatchResponseRow` in batch validate responses. See the API docs for allowed values.
- **ZBGetApiUsageResponse** – Includes per-status and per–sub-status counts (e.g. `SubStatusMxForward`, `SubStatusAlternate`, `SubStatusAllowed`, `SubStatusBlocked`, `SubStatusGold`).
- **ZBFileStatusResponse** – Includes `ErrorReason` for file processing errors when present, and `FilePhase2Status` (`file_phase_2_status`) when the bulk API returns it (e.g. after optional phase 2 processing).
- **ZBDownloadType** – `Phase1`, `Phase2`, or `Combined` for bulk `getfile` `download_type` (validation and scoring).
- **ZBGetFileResponse** – Returned only when the file was saved; `LocalFilePath` is its full path. A JSON body in place of the file (e.g. file not ready, or an error with HTTP 200), whatever its content type, is an error: nothing is written, and the failure callback gets the API's message.

## Examples
You can now use any of the SDK methods, for example:
* ##### Validate an email address
```c#
var email = "<EMAIL_ADDRESS>";   // The email address you want to validate
var ipAddress = "127.0.0.1";     // The IP Address the email signed up from (Optional)

ZeroBounce.Instance.Validate(email, ipAddress,
    response =>
    {
        Debug.WriteLine("Validate success response " + response);
        // ... your implementation
    },
    error =>
    {
        Debug.WriteLine("Validate failure error " + error);
        // ... your implementation
    });
```

* ##### Validate a batch of email addresses
```c#
var email = "<EMAIL_ADDRESS>";   // The email address you want to validate
var ipAddress = "127.0.0.1";     // The IP Address the email signed up from (Optional)

List<ZBValidateEmailRow> emailBatch = new List<ZBValidateEmailRow>
{ 
    new ZBValidateEmailRow { EmailAddress = email, IpAddress = ipAddress }
};
ZeroBounce.Instance.ValidateBatch(emailBatch,
    response =>
    {
        Debug.WriteLine(response.EmailBatch[0].Address);
        // ... your implementation
    },
    error =>
    {
        Debug.WriteLine("Validate failure error " + error);
        // ... your implementation
    });
```

* ##### Check how many credits you have left on your account
```c#
ZeroBounce.Instance.GetCredits(
    response =>
    {
        Debug.WriteLine("GetCredits success response " + response);
        // your implementation
    },
    error =>
    {
        Debug.WriteLine("GetCredits failure error " + error);
        // your implementation
    });
```

* ##### Check your API usage for a given period of time
```c#
var startDate = new DateTime(2024, 01, 01); // Start date (yyyy-MM-dd)
var endDate = new DateTime(2024, 01, 31);   // End date (yyyy-MM-dd)

ZeroBounce.Instance.GetApiUsage(startDate, endDate,
    response =>
    {
        Debug.WriteLine("GetApiUsage success response " + response);
        // ... your implementation
    },
    error =>
    {
        Debug.WriteLine("GetApiUsage failure error " + error);
        // ... your implementation
    });
```

* ##### Use the Activity API endpoint to gather insights into your subscribers' overall email engagement
```c#
var email = "valid@example.com";    // Subscriber email address

ZeroBounce.Instance.GetActivity(email,
    response =>
    {
        Debug.WriteLine("GetActivity success response " + response);
        // ... your implementation
    },
    error =>
    {
        Debug.WriteLine("GetActivity failure error " + error);
        // ... your implementation
    });
```

* ##### Use the Email Finder API endpoint to identify the correct email format when you provide a name and email domain or company name.
```c#
var domain = "example.com";  // The email domain for which to find the email format.
var companyName = "Example"; // The company name for which to find the email format.
var firstName = "john";      // The first name of the person whose email format is being searched.
var middleName = "";         // The middle name of the person whose email format is being searched. [optional]
var lastName = "doe";        // The last name of the person whose email format is being searched. [optional]

ZeroBounce.Instance.FindEmailByDomain(domain, firstName, middleName, lastName,
    response =>
    {
        Debug.WriteLine("EmailFinder success response " + response);
        // ... your implementation
    },
    error =>
    {
        Debug.WriteLine("EmailFinder failure error " + error);
        // ... your implementation
    });

ZeroBounce.Instance.FindEmailByCompanyName(companyName, firstName, middleName, lastName,
    response =>
    {
        Debug.WriteLine("EmailFinder success response " + response);
        // ... your implementation
    },
    error =>
    {
        Debug.WriteLine("EmailFinder failure error " + error);
        // ... your implementation
    });
```

* ##### Use the Domain Search API endpoint to identify the email domain when you provide a domain or company name.
```c#
var domain = "example.com";  // The email domain for which to find the email format.
var companyName = "Example"; // The company name for which to find the email format.

ZeroBounce.Instance.FindDomainByDomain(domain,
    response =>
    {
        Debug.WriteLine("DomainSearch success response " + response);
        // ... your implementation
    },
    error =>
    {
        Debug.WriteLine("DomainSearch failure error " + error);
        // ... your implementation
    });

ZeroBounce.Instance.FindDomainByCompanyName(companyName,
    response =>
    {
        Debug.WriteLine("DomainSearch success response " + response);
        // ... your implementation
    },
    error =>
    {
        Debug.WriteLine("DomainSearch failure error " + error);
        // ... your implementation
    });
```

* ##### The `SendFile` endpoint allows you to submit a file for bulk email validation
```c#
var filePath = "<FILE_PATH>"; // The csv or txt file
var options = new ZeroBounce.SendFileOptions();

options.ReturnUrl = "https://domain.com/called/after/processing/request";
options.EmailAddressColumn=3;           // The index of "email" column in the file. Index starts at 1
options.FirstNameColumn = 4;            // The index of "first name" column in the file
options.LastNameColumn = 5;             // The index of "last name" column in the file
options.GenderColumn = 6;               // The index of "gender" column in the file
options.IpAddressColumn = 7;            // The index of "IP address" column in the file
options.HasHeaderRow = true;            // If this is `true` the first row is considered as table headers. Left unset, it is not sent.
options.RemoveDuplicate = false;        // If you want the system to remove duplicate emails (true or false, default is true). Left unset, it is not sent and the API removes duplicates. Please note that if we remove more than 50% of the lines because of duplicates (parameter is true), system will return a 400 bad request error as a safety net to let you know that more than 50% of the file has been modified.
// Optional: request catch-all (phase 2) after phase 1 when Verify+ rules apply — see [v2 send file](https://www.zerobounce.net/docs/email-validation-api-quickstart/v2-send-file)
options.AllowPhase2 = true;

ZeroBounce.Instance.SendFile(
    filePath,
    options,
    response =>
    {
        Debug.WriteLine("SendFile success response " + response);
        // ... your implementation
    },
    error =>
    {
        Debug.WriteLine("SendFile failure error " + error);
        // ... your implementation
    });
```

Bulk validation uses `https://bulkapi.zerobounce.net/v2`. See [v2 send file](https://www.zerobounce.net/docs/email-validation-api-quickstart/v2-send-file), [v2 file status](https://www.zerobounce.net/docs/email-validation-api-quickstart/v2-file-status), and [v2 get file](https://www.zerobounce.net/docs/email-validation-api-quickstart/v2-get-file).

* ##### The `GetFile` endpoint downloads the validation results for a file submitted via `SendFile`
```c#
var fileId = "<FILE_ID>";                       // The returned file ID when calling sendfile API
var localDownloadPath = "<FILE_DOWNLOAD_PATH>"; // The location where the downloaded file will be saved

ZeroBounce.Instance.GetFile(fileId, localDownloadPath,
    response =>
    {
        Debug.WriteLine("GetFile success response " + response);
        // ... your implementation
    },
    error =>
    {
        Debug.WriteLine("GetFile failure error " + error);
        // ... your implementation
    });
```

Optional query parameters (validation `getfile` only for `ActivityData`; scoring `ScoringGetFile` ignores `ActivityData`):

```c#
var fileId = "<FILE_ID>";
var localDownloadPath = "<FILE_DOWNLOAD_PATH>";

ZeroBounce.Instance.GetFile(
    fileId,
    localDownloadPath,
    new ZeroBounce.GetFileOptions
    {
        DownloadType = ZBDownloadType.Combined,  // phase_1 | phase_2 | combined — see v2 get file docs
        ActivityData = true                      // optional; [activity data](https://www.zerobounce.net/docs/activity-data)
    },
    response => { /* ... */ },
    error => { /* ... */ });

ZeroBounce.Instance.ScoringGetFile(
    fileId,
    localDownloadPath,
    new ZeroBounce.GetFileOptions { DownloadType = ZBDownloadType.Phase2 },
    response => { /* ... */ },
    error => { /* ... */ });
```

`phase_2` / `combined` downloads apply when phase 2 was enabled for the file and `file_phase_2_status` is `Complete`. JSON error bodies may still use HTTP 200; the SDK surfaces them via the failure callback.

* ##### Check the status of a file uploaded via `SendFile`
```c#
var fileId = "<FILE_ID>";                       // The returned file ID when calling sendfile API

ZeroBounce.Instance.FileStatus(fileId,
    response =>
    {
        Debug.WriteLine("FileStatus success response " + response);
        // ... your implementation
    },
    error =>
    {
        Debug.WriteLine("FileStatus failure error " + error);
        // ... your implementation
    });
```

* ##### Deletes a file submitted via `SendFile`. File can be deleted only when its status is _`Complete`_
```c#
var fileId = "<FILE_ID>";                       // The returned file ID when calling sendfile API

ZeroBounce.Instance.DeleteFile(fileId,
    response =>
    {
        Debug.WriteLine("DeleteFile success response " + response);
        // ... your implementation
    },
    error =>
    {
        Debug.WriteLine("DeleteFile failure error " + error);
        // ... your implementation
    });
```

### AI Scoring API

* ##### The `ScoringSendFile` endpoint allows you to submit a file for bulk AI scoring
```c#
var filePath = "<FILE_PATH>"; // The csv or txt file

var options = new ZeroBounce.SendFileOptions();

options.ReturnUrl = "https://domain.com/called/after/processing/request";
options.EmailAddressColumn=3;           // The index of "email" column in the file. Index starts at 1
options.HasHeaderRow = true;            // If this is `true` the first row is considered as table headers
// options.AllowPhase2 is not sent for scoring sendfile (validation bulk only).

ZeroBounce.Instance.ScoringSendFile(
    filePath,
    options,
    response =>
    {
        Debug.WriteLine("SendFile success response " + response);
        // ... your implementation
    },
    error =>
    {
        Debug.WriteLine("SendFile failure error " + error);
        // ... your implementation
    });
```

* ##### The `ScoringGetFile` endpoint downloads the results for a file submitted via `ScoringSendFile`
```c#
var fileId = "<FILE_ID>";                       // The returned file ID when calling scoringSendfile API
var localDownloadPath = "<FILE_DOWNLOAD_PATH>"; // The location where the downloaded file will be saved

ZeroBounce.Instance.ScoringGetFile(fileId, localDownloadPath,
    response =>
    {
        Debug.WriteLine("GetFile success response " + response);
        // ... your implementation
    },
    error =>
    {
        Debug.WriteLine("GetFile failure error " + error);
        // ... your implementation
    });
```

* ##### Check the status of a file uploaded via `ScoringSendFile`
```c#
var fileId = "<FILE_ID>";                       // The returned file ID when calling scoringSendfile API

ZeroBounce.Instance.ScoringFileStatus(fileId,
    response =>
    {
        Debug.WriteLine("FileStatus success response " + response);
        // ... your implementation
    },
    error =>
    {
        Debug.WriteLine("FileStatus failure error " + error);
        // ... your implementation
    });
```

* ##### Deletes a file submitted via `ScoringSendFile`. File can be deleted only when its status is _`Complete`_
```c#
var fileId = "<FILE_ID>";                       // The returned file ID when calling scoringSendfile API

ZeroBounce.Instance.ScoringDeleteFile(fileId,
    response =>
    {
        Debug.WriteLine("DeleteFile success response " + response);
        // ... your implementation
    },
    error =>
    {
        Debug.WriteLine("DeleteFile failure error " + error);
        // ...your implementation
    });
```

## Validate options

`Validate` takes a `ZBValidateOptions`. An option left `null` is not sent, and
booleans go on the wire as the strings `"true"`/`"false"`.

```csharp
var options = new ZBValidateOptions
{
    Timeout = 30,                 // 3-60 seconds
    ActivityData = true,          // fills ActiveInDays / ActiveFirstSeen
    VerifyPlus = true,
    DomainInfo = true,            // fills DomainWebsiteExists / DomainRegistrantCompanyName / DomainDetectedServices
    AwaitDomainInfo = true,       // wait for the domain lookup (up to ~30 s); needs DomainInfo
    GreylistProcessing = true,
    CallbackUrl = "https://example.com/greylist",
    UsePost = true                // form-encoded POST /v2/validate instead of GET
};

ZeroBounce.Instance.Validate("<EMAIL>", "", options,
    response =>
    {
        Console.WriteLine(response.Status);
        // "true", "false" or "unchecked"; the company is "not_found" when unknown
        Console.WriteLine(response.DomainWebsiteExists + " / " + response.DomainRegistrantCompanyName);
        // null when the API sent none; both lists are empty when nothing was found
        foreach (var service in response.DomainDetectedServices?.Services ?? new List<ZBDetectedService>())
            Console.WriteLine(service.Name + " (" + service.Category + ")");
    },
    error => Console.WriteLine(error));
```

`AwaitDomainInfo` (sent as `await`) only takes effect with `DomainInfo = true`
and can add up to about 30 seconds to the call, so keep the HTTP timeout at 60
seconds or more (the default is 120). `ValidateBatch` never sends it.

`CallbackUrl` is where the greylist retry posts its result, so it is rejected
without `GreylistProcessing = true` — before any request is sent. While that
retry is still running the API answers with a `Message` instead of a result,
which lands on `response.Message`.

`ValidateBatch` takes the same `ZBValidateOptions`, but sends only `Timeout`
(10-120 seconds there), `ActivityData` and `VerifyPlus`. It ignores `UsePost`,
`DomainInfo`, `AwaitDomainInfo`, `GreylistProcessing` and `CallbackUrl` without checking them.

## Errors and `LastApiError`

Failures arrive at the failure callback as a short message. `LastApiError`
describes the most recent call on the client: `null` after a success, otherwise
that message together with the HTTP status, so a Cloudflare 403 can be told
apart from an API 400 or 404. The status is `0` when the failure never reached
the API: a rejected argument, a missing file, or a transport error.

```csharp
ZeroBounce.Instance.GetCredits(
    response => Console.WriteLine(response.Credits),
    message =>
    {
        var detail = ZeroBounce.Instance.LastApiError;
        Console.WriteLine(detail.StatusCode + ": " + detail.Message);
    });
```

## Bulk email finder and domain search

The examples from here on pass `ok` and `error` for the two callbacks. Any
lambda or method of the right type will do; for example:

```csharp
void ok<T>(T response) => Console.WriteLine(response);
void error(string message) => Console.WriteLine(message);
```

Upload a file of domains and get the addresses back. The email finder needs a
name to work from, so either `FirstNameColumn` or `FullNameColumn` is required
alongside the domain column; a call without either is rejected before the
upload. Column `0` means "not set".

```csharp
var zb = ZeroBounce.Instance;

zb.SendEmailFinderFile("<FILE_PATH>", 1,                 // domain_column
    new ZeroBounce.EmailFinderSendFileOptions
    {
        FirstNameColumn = 2,                             // or FullNameColumn
        LastNameColumn = 3,
        HasHeaderRow = true
    },
    ok, error);
zb.EmailFinderFileStatus("<FILE_ID>", ok, error);
zb.EmailFinderGetFile("<FILE_ID>", "<LOCAL_PATH>", ok, error);
zb.EmailFinderDeleteFile("<FILE_ID>", ok, error);

zb.SendDomainSearchFile("<FILE_PATH>", 1,                // domain_column
    new ZeroBounce.DomainSearchSendFileOptions { HasHeaderRow = true }, ok, error);
```

## S3 and SFTP/FTP bulk

Queue a job on a file that already sits in your Amazon S3 bucket, or on your
SFTP/FTP server. See the [S3](https://www.zerobounce.net/docs/api-integrations/amazon-s3-bulk-api)
and [SFTP](https://www.zerobounce.net/docs/api-integrations/sftp_bulk_api) docs.
These live on the bulkapi host *without* the `/v2` path.

```csharp
var zb = ZeroBounce.Instance;

// Amazon S3. FileName is the full path, as returned by ListS3Files.
// FileName and ReturnUrl are required on every one of these jobs.
var s3 = new ZeroBounce.BulkFileJobOptions
{
    FileName = "lists/leads.csv",
    HasHeaderRow = true,
    ReturnUrl = "https://example.com/zerobounce-done"
};
zb.EmailFinderS3File(s3, ok, error);
zb.DomainSearchS3File(s3, ok, error);

// Validate and score take the same two required fields, plus their own.
zb.ValidateS3File(new ZeroBounce.ValidateS3FileOptions
{
    FileName = "lists/leads.csv",
    ReturnUrl = "https://example.com/zerobounce-done",
    HasHeaderRow = true,
    EmailAddressColumn = 1
}, ok, error);

zb.ScoreS3File(new ZeroBounce.ScoreS3FileOptions
{
    FileName = "lists/leads.csv",
    ReturnUrl = "https://example.com/zerobounce-done",
    HasHeaderRow = true
}, ok, error);

zb.ExportS3File("<FILE_ID>", "bucket-out", ok, error);

// SFTP/FTP. The server, path and protocol come from your ZeroBounce settings.
// The docs list FileName as optional for ValidateSFTPFile, but the live API
// requires it there too.
var sftp = new ZeroBounce.BulkFileJobOptions
{
    FileName = "my_file.txt",
    HasHeaderRow = true,
    ReturnUrl = "https://example.com/zerobounce-done"
};
zb.ValidateSFTPFile(sftp, ok, error);
zb.ScoreSFTPFile(sftp, ok, error);
zb.EmailFinderSFTPFile(sftp, ok, error);
zb.DomainSearchSFTPFile(sftp, ok, error);

// Note the field: this one takes export_path, not export_bucket.
// null uses the export path from your settings.
zb.ExportSFTPFile("<FILE_ID>", "/exports", ok, error);
```

## Inbox Placement Tester

Runs on its own host, authenticates with an `Authorization: Bearer` header, and
sends camelCase JSON bodies. It spends the account's inbox-test credits.

```csharp
var zb = ZeroBounce.Instance;

zb.GetInboxPlacementProviders(ok, error);
zb.GetInboxPlacementTestTypes(ok, error);

// The name is at most 64 characters and TestType is 1, 2 or 3. Type 1 sends
// your own campaign to the seeds, so it needs the address you will send from.
zb.CreateInboxPlacementTest("Launch",
    new ZeroBounce.CreateInboxPlacementTestOptions
    {
        TestType = 1,
        SenderEmail = "news@example.com",
        WebhookUrl = "https://example.com/ipt-webhook"
    },
    ok, error);

// Send your campaign to the seeds you got back, then read the results.
zb.GetInboxPlacementTest("<TEST_ID>", ok, error);

// Status is "running" or "finished" and PageSize is 1-100; both are checked
// before the request. The page size goes on the wire as page_size: as pageSize
// the API ignores it and answers with the whole list.
zb.ListInboxPlacementTests(
    new ZeroBounce.ListInboxPlacementTestsOptions
    {
        Status = "finished",
        Page = 1,
        PageSize = 25,
        CreatedAfter = "2026-01-01",
        CreatedBefore = "2026-02-01"
    }, ok, error);
zb.SetInboxPlacementWebhook("https://example.com/ipt-webhook", ok, error);
zb.GetInboxPlacementWebhook(ok, error);
// The delete answers HTTP 204 with an empty body; that is the success.
zb.DeleteInboxPlacementTest("<TEST_ID>", ok, error);
```

## Per-API base URLs

The list evaluator and the Inbox Placement Tester are separate hosts, so
overriding the main base URL alone leaves them pointing at the live API.

```csharp
ZeroBounce.Instance.SetListEvaluatorBaseUrl("https://bulkapi.zerobounce.net/v2/listevaluator");
ZeroBounce.Instance.SetInboxPlacementBaseUrl("https://bulkapi.zerobounce.net/api/ipt");
```

## Warmup API

The Warmup API is a separate product. It has its own host, its own team-scoped key, and its own client; your validation key will not work with it.

```csharp
var warmup = new ZeroBounceWarmup();
warmup.Initialize("<YOUR_WARMUP_API_KEY>");

warmup.ListSendingAccounts(ok, error);
warmup.GetProgressToday(ok, error);
warmup.DownloadSeeds(csv => Console.WriteLine(csv), error);   // columns seed,provider
```

Add a from-address you run yourself, with one of the five standard engagement rules (0 Default, 1 Slow Pace, 2 Repair, 3 Boost, 4 Protect):

```csharp
warmup.AddSendingAccount("sender@example.com", "self_managed",
    new ZeroBounceWarmup.AddSendingAccountOptions { EngagementRuleId = 0 }, ok, error);
```

A custom engagement rule can be changed only once every seven days; inside that window the API answers 429.

```csharp
warmup.CreateCustomEngagement("sender@example.com", 20, 20, 35, ok, error);  // reply, important, click %
```

`CheckDomainDmarc` takes an **email address**, not a domain — the live API rejects a bare domain even though the docs describe one:

```csharp
warmup.CheckDomainDmarc("sender@example.com", null, ok, error);
```

Every documented empty success (204, or an empty 200) arrives as a `null` payload, and a payload that is not a JSON object — `/seeds` is an array, `/seed-count` a bare number — arrives as that `JToken`. `warmup.LastApiError` describes the most recent call the same way as on `ZeroBounce`: `null` after a success, otherwise the short message the failure callback was given plus the HTTP status. Nothing is stored by `TestSmtpConfiguration`, and the credentials you pass it are masked out of any error it raises.

## Testing code that uses the SDK

`ZeroBounce` implements `IZeroBounce` and `ZeroBounceWarmup` implements `IZeroBounceWarmup`. Each interface has every API call of its client, and `LastApiError`, with the same signatures. Take the interface where your code needs a client, pass the real one in, and mock the interface in your tests (Moq, NSubstitute or a fake of your own):

```csharp
public class SignupChecker
{
    private readonly IZeroBounce _zeroBounce;
    public SignupChecker(IZeroBounce zeroBounce) => _zeroBounce = zeroBounce;

    public bool IsDeliverable(string email)
    {
        var valid = false;
        _zeroBounce.Validate(email, "", r => valid = r.Status == ZBValidateStatus.Valid, _ => { });
        return valid;
    }
}

// Production
ZeroBounce.Instance.Initialize("<YOUR_API_KEY>");
var checker = new SignupChecker(ZeroBounce.Instance);

// Test, with Moq
var zb = new Mock<IZeroBounce>();
zb.Setup(z => z.Validate(It.IsAny<string>(), It.IsAny<string>(),
        It.IsAny<Action<ZBValidateResponse>>(), It.IsAny<Action<string>>()))
    .Callback<string, string, Action<ZBValidateResponse>, Action<string>>(
        (_, _, ok, _) => ok(new ZBValidateResponse { Status = ZBValidateStatus.Valid }));
Assert.That(new SignupChecker(zb.Object).IsDeliverable("user@example.com"), Is.True);
```

Setup is not on the interfaces: `ZeroBounce.Instance`, the `Initialize` overloads, `SetListEvaluatorBaseUrl` / `SetInboxPlacementBaseUrl` and the `ZeroBounceWarmup` constructor stay on the classes, so code that receives a client never handles the key. The interfaces are meant to be mocked, not implemented: new API methods are added to them in minor releases, so a class of your own that implements one may stop compiling after an upgrade.

## Live API suite

`dotnet build` and `dotnet test` at the repo root never touch the network: the live suite is its own project and is not in the solution, so CI does not even build it. It needs real keys, which come from the environment and are never written anywhere:

```bash
export ZEROBOUNCE_API_KEY=...          # validation API
export ZEROBOUNCE_WARMUP_API_KEY=...   # Warmup API
dotnet run --project ZeroBounceLiveApi
```

By default it only makes free calls: sandbox addresses, reads, and requests that are expected to fail but still prove the API accepts the payload. It checks that the credit balance did not move. Two flags opt in to more:

| Flag | What it adds |
| --- | --- |
| `ZEROBOUNCE_LIVE_SPEND=1` | billable calls (scoring, activity, email finder) and a bulk round trip that deletes its own job |
| `ZEROBOUNCE_LIVE_CHANGES=1` | reversible account changes — a test filter and a self-managed Warmup sending account — each undone in cleanup even when a check fails |

It never creates an Inbox Placement test, sets the Inbox Placement webhook, or starts ZB-managed Warmup onboarding, because the API cannot undo any of those.

Run it by hand before every release: the offline suite proves the SDK sends what we think it sends, and only the live suite proves the API accepts it.

## DEVELOPMENT

### Run tests with Docker

**Preferred:** from the **`sdk-docs/`** folder in the SDKs monorepo; the C# tree is mounted into the container so you always test your working copy:

```bash
cd sdk-docs
docker compose build csharp
docker compose run --rm csharp
```

**From this directory only:** build the toolchain image, then mount this folder at `/app`:

```bash
docker build -t zerobounce-csharp-sdk:tool .
docker run --rm -v "$(pwd)":/app -w /app zerobounce-csharp-sdk:tool
```

### Test / build (local .NET SDK)

If you have the .NET SDK installed locally, you can still use `dotnet test` / `dotnet build`.

## Publish

1. Bump `PackageVersion` in `ZeroBounceSDK/ZeroBounceSDK.csproj`, commit, tag (`vX.Y.Z`), push tag.
2. **Actions → Publish → Run workflow** with that tag.

Registry: [ZeroBounce.SDK on NuGet](https://www.nuget.org/packages/ZeroBounce.SDK)

## License

MIT. See [LICENSE](LICENSE).
