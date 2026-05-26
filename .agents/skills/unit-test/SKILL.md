---
name: unit-test
description: Write NUnit unit tests following project conventions — AAA, Shouldly, FakeItEasy, Verify.NUnit snapshots, parameterized tests, builders, and codebooks. Use when asked to write or add tests for any class or feature.
---

Write NUnit unit tests for: $ARGUMENTS

Follow every rule below without exception.

---

## Project conventions

### File and class naming

- Name every test class with the `Fixture` suffix — `EmailSender.cs` → `EmailSenderFixture.cs`.
- Do **not** add `[TestFixture]` — NUnit discovers classes automatically via `[Test]` methods.
- Test classes are always `internal sealed`.
- Mirror the production folder structure under the test project root.

### Test method naming

Descriptive PascalCase — no underscores, no method-name or constructor prefixes:

```csharp
// correct
WhenPickupDirectoryMissingCreatesItBeforeSaving
SendWritesEmlFileToPickupDirectory
ThrowsWhenRecipientsListIsEmpty
GenerateEmailContentAppliesAllReplacements

// wrong
Send_WhenPickupDirectoryMissing_CreatesDirectory
EmailClientStub_Send_WritesEmlFile
whenPickupDirectoryMissingCreatesIt
sendWritesEmlFileToPickupDirectory
```

---

## AAA — blank lines only, no comments

Separate Arrange / Act / Assert with a **blank line only**. Never write `// Arrange`, `// Act`, or `// Assert`:

```csharp
[Test]
public async Task SendWritesEmlFileToPickupDirectory()
{
    var email = new EmailMessageBuilder().Build();

    await _emailClientStub.Send(email);

    Directory.GetFiles(Settings.PickupDirectory).ShouldHaveSingleItem();
}
```

Every test has exactly one Act line (or one `await`). When the Act is expected to throw, capture it with a lambda — still one line:

```csharp
[Test]
public void ThrowsWhenRecipientsListIsEmpty()
{
    Action act = () => new EmailMessage(Subjects.Valid, Contents.Valid, Array.Empty<string>());

    Should.Throw<InvalidOperationException>(act);
}
```

---

## Libraries

### Assertions — Shouldly only

Never use `Assert.*`. Every assertion goes through Shouldly:

```csharp
result.ShouldBe(Subjects.Valid);
result.ShouldBeNull();
collection.ShouldContain(x => x.Contains(Recipients.Valid));
Should.Throw<InvalidOperationException>(act).Message.ShouldContain("receivers");
```

Common Shouldly methods:

| FluentAssertions (old) | Shouldly |
|---|---|
| `x.Should().Be(y)` | `x.ShouldBe(y)` |
| `x.Should().BeTrue()` | `x.ShouldBeTrue()` |
| `x.Should().BeFalse()` | `x.ShouldBeFalse()` |
| `x.Should().BeNull()` | `x.ShouldBeNull()` |
| `x.Should().BeEmpty()` | `x.ShouldBeEmpty()` |
| `act.Should().Throw<T>()` | `Should.Throw<T>(act)` |
| `col.Should().ContainSingle().Which.Should().Be(x)` | `col.ShouldHaveSingleItem().ShouldBe(x)` |
| `col.Should().HaveCount(n)` | `col.Count.ShouldBe(n)` |
| `col.Should().ContainInOrder(a, b)` | `col.ShouldBe(new[] { a, b })` |

### Mocks — FakeItEasy

Create fakes in `[SetUp]`, assign to fields. Initialize fields with `= null!` — the project has `nullable: enable`:

```csharp
internal sealed class EmailSenderFixture
{
    private IEmailClient _emailClient = null!;
    private EmailSender _emailSender = null!;

    [SetUp]
    public void SetUp()
    {
        _emailClient = A.Fake<IEmailClient>();
        _emailSender = new EmailSender(_emailClient);
    }
}
```

Configure return values with `A.CallTo`:

```csharp
A.CallTo(() => _emailClient.Send(A<EmailMessage>.Ignored)).Returns(Task.CompletedTask);
```

Verify calls with `MustHaveHappened`:

```csharp
A.CallTo(() => _emailClient.Send(A<EmailMessage>.That.Matches(m =>
        m.Subject == Subjects.Valid && m.To.Contains(Recipients.Valid))))
    .MustHaveHappenedOnceExactly();
```

### Snapshots — Verify.NUnit

Use **only** for integration tests and output too complex to assert property-by-property, e.g. verifying rendered HTML from a `BaseEmailTemplate`. Do not use Verify for plain unit tests — use Shouldly there.

```csharp
[Test]
public async Task GenerateEmailContentRendersTemplate()
{
    var template = new WelcomeEmailTemplate(name: "Nikola");

    var result = await template.GenerateEmailContent();

    await Verify(result);
}
```

On the first run Verify writes a `.received.txt` file. Review it, then rename it to `.verified.txt` to approve the snapshot. Commit `.verified.txt` files alongside the tests.

### Integration tests — WebApplicationFactory + Autofac

Inherit from `WebApplicationFactory<Program>` and override `CreateHost` to replace Autofac registrations via `ConfigureContainer<ContainerBuilder>`. Override `Dispose(bool)` — do **not** re-declare `IDisposable`, the base already provides it:

```csharp
internal sealed class EmailEndpointFixture : WebApplicationFactory<Program>
{
    private HttpClient _client = null!;

    [SetUp]
    public void SetUp()
    {
        _client = CreateClient();
    }

    protected override IHost CreateHost(IHostBuilder builder)
    {
        builder.ConfigureContainer<ContainerBuilder>(c =>
            c.RegisterInstance(A.Fake<IEmailClient>()).As<IEmailClient>().SingleInstance());

        return base.CreateHost(builder);
    }

    [Test]
    public async Task SendEndpointReturnsAccepted()
    {
        var response = await _client.PostAsJsonAsync("/emails/send", new { to = Recipients.Valid, subject = Subjects.Valid });

        response.StatusCode.ShouldBe(HttpStatusCode.Accepted);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) {
            _client.Dispose();
        }

        base.Dispose(disposing);
    }
}
```

Assert HTTP status with Shouldly; assert response body with Verify.

---

## Eliminating duplication

### Always scan before writing a new `[Test]`

Before writing any new `[Test]` method, check whether an existing test has the same body structure differing only in literal values. If yes, collapse both into one parameterized method — even when the test names differ.

Common smell: multiple tests that call the same setup, the same `_sut` method, and the same assertion chain, differing only in one value.

### Private helper methods

Extract repeated Arrange logic into a `private` (or `private static`) method named after what it produces:

```csharp
private EmailMessage CreateEmailWithSingleRecipient() =>
    new EmailMessageBuilder().WithTo(Recipients.Valid).Build();
```

### Builders — when construction is non-trivial

Introduce a builder when an object has more than ~3 required parameters or when different tests need different subsets of optional state. Builders live in a **separate file** (`Builders/EmailMessageBuilder.cs`) — never as nested classes:

```csharp
internal sealed class EmailMessageBuilder
{
    private string _subject = Subjects.Valid;
    private string _content = Contents.Valid;
    private IEnumerable<string> _to = new[] { Recipients.Valid };

    public EmailMessageBuilder WithSubject(string subject)
    {
        _subject = subject;
        return this;
    }

    public EmailMessageBuilder WithContent(string content)
    {
        _content = content;
        return this;
    }

    public EmailMessageBuilder WithTo(params string[] to)
    {
        _to = to;
        return this;
    }

    public EmailMessage Build()
    {
        return new(_subject, _content, _to);
    }
}
```

Add builder methods only when a test actually needs them.

---

## Parameterized tests

### `[TestCase]` — when data fits inline

```csharp
[TestCase(null)]
[TestCase("")]
[TestCase("   ")]
public void ThrowsWhenSubjectIsNullOrWhitespace(string? subject)
{
    Action act = () => new EmailMessage(subject!, Contents.Valid, new[] { Recipients.Valid });

    Should.Throw<ArgumentNullException>(act);
}
```

### `[TestCaseSource]` — when data is complex or needs a display name

Source methods live in a **separate class** suffixed `Source` (`EmailMessageSource.cs`), never as private methods in the fixture. Reference the source class via `typeof`:

```csharp
[TestCaseSource(typeof(EmailMessageSource), nameof(EmailMessageSource.InvalidRecipientCases))]
public void ThrowsForInvalidRecipients(IEnumerable<string> recipients)
{
    Action act = () => new EmailMessage(Subjects.Valid, Contents.Valid, recipients);

    Should.Throw<ArgumentException>(act);
}
```

```csharp
// EmailMessageSource.cs
internal static class EmailMessageSource
{
    public static IEnumerable<TestCaseData> InvalidRecipientCases()
    {
        yield return new TestCaseData(Array.Empty<string>()).SetName("emptyList");
        yield return new TestCaseData((IEnumerable<string>)null!).SetName("nullList");
    }
}
```

If a source method requires helper types, declare those types as `internal sealed class` in the Source file — not as `file` types — so the fixture file can also reference them directly.

When all Arrange comes from parameters there is no Arrange block — the Act line starts the body.

---

## Codebooks

Codebooks are `internal static class` containers that name magic literals. They live in **separate files** (`Codebooks/Subjects.cs`, etc.) — never as nested classes:

```csharp
internal static class Subjects
{
    public const string Valid = "Welcome to GMForce";
    public const string Empty = "";
    public const string Long = "This subject line exceeds the maximum allowed length for email subjects in most clients";
}

internal static class Recipients
{
    public const string Valid = "user@example.com";
    public const string MissingAt = "userexample.com";
    public const string MissingDomain = "user@";
    public const string Empty = "";
}

internal static class Contents
{
    public const string Valid = "<p>Hello!</p>";
    public const string Empty = "";
}

internal static class PickupPaths
{
    public static string Temp => Path.Combine(Path.GetTempPath(), "gmforce-emails-tests");
}
```

Shared pre-built domain objects reused across multiple fixture classes go in a `TestData` file alongside the codebooks.

---

## What NOT to do

- Do not use underscores in test method names.
- Do not use camelCase for test method names — PascalCase only.
- Do not add `[TestFixture]` to classes whose names end with `Fixture`.
- Do not write `// Arrange`, `// Act`, or `// Assert` comments.
- Do not use `Assert.*` or any other assertion library — Shouldly only.
- Do not leave empty catch blocks.
- Do not write separate `[Test]` methods for cases that differ only in input values — use `[TestCase]` or `[TestCaseSource]`. Always check before writing any new `[Test]`.
- Do not create nested classes for builders, codebooks, or source data.
- Do not declare `[TestCaseSource]` data as private methods inside the fixture — use a separate `*Source` class.
- Do not re-declare `IDisposable` on a class that already inherits it — override `Dispose(bool)` instead.

---

## General rules

- `[SetUp]` only for state that **every** test in the class needs; use a private factory method for state needed by only some tests.
- Name the system-under-test field after the concrete type, camelCase with underscore prefix: `EmailSender _emailSender`, `EmailClientStub _emailClientStub`.
- One assertion concept per test — multiple `ShouldBe` / `Should*` calls are fine when they verify the same logical outcome.
- Never assert on implementation details or internal state.
- Never use `Thread.Sleep` or `DateTime.Now` — inject `TimeProvider` or a fake.
- No logic (loops, conditionals) inside test methods; keep it in builders or source methods.

---

## Checklist before finishing

- [ ] Scanned for duplication — no two `[Test]` methods with identical structure differing only in data
- [ ] Every test follows AAA separated by blank lines — no AAA comments
- [ ] Method names are descriptive PascalCase — no underscores, no camelCase, no prefixes
- [ ] Test class is `internal sealed`, no `[TestFixture]`, `Fixture` suffix
- [ ] All assertions use Shouldly — no `Assert.*`, no other assertion library
- [ ] Fakes created with FakeItEasy (`A.Fake<T>()`) in `[SetUp]`, fields initialized with `= null!`
- [ ] Complex output verified with Verify.NUnit; `.verified.txt` committed
- [ ] Integration tests override `Dispose(bool)` for cleanup
- [ ] Magic literals replaced by codebook entries
- [ ] Builders, codebooks, and source classes are separate files, not nested classes
- [ ] `[TestCaseSource]` data lives in a `*Source` class referenced via `typeof`
