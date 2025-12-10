using Microsoft.Playwright;

namespace E2ETests;

[TestClass]
public class Test1 : PageTest
{
    private const string BaseUrl = "https://eventplanningappwindows-f4cnfkdfghhaa5e7.westeurope-01.azurewebsites.net";

    [TestInitialize]
    public async Task TestInitialize()
    {
        // Start tracing before each test
        await Context.Tracing.StartAsync(new()
        {
            Screenshots = true,
            Snapshots = true,
            Sources = true
        });
    }

    [TestCleanup]
    public async Task TestCleanup()
    {
        // Stop tracing after each test and save to file
        var testName = TestContext?.TestName ?? "unknown";
        await Context.Tracing.StopAsync(new()
        {
            Path = $"traces/{testName}_{DateTime.Now:yyyyMMdd_HHmmss}.zip"
        });
    }

    [TestMethod]
    public async Task CreateNewEvent_WithValidData_DisplaysCorrectlyOnDetailsPage()
    {
        // Arrange - Navigate to Events page
        await Page.GotoAsync($"{BaseUrl}/events");
        await Expect(Page).ToHaveTitleAsync(new Regex("Events"));

        // Generate unique test data
        var eventName = $"Test Event {DateTime.Now:yyyyMMddHHmmss}";
        var location = "Test Location Conference Center";
        var contactPerson = "Jane Doe";
        var contactPhone = "1234567890";
        var contactEmail = "jane.doe@test.com";
        var description = "This is a test event description for automated testing";
        
        // Use today's date and future time
        var startDate = DateTime.Now.Date.AddHours(10);
        var endDate = startDate.AddHours(6);

        // Act - Click Create Event button
        await Page.GetByRole(AriaRole.Button, new() { Name = "Create Event" }).ClickAsync();
        
        // Wait for the create form to be visible
        await Expect(Page.GetByPlaceholder("Enter event name")).ToBeVisibleAsync();

        // Fill in event details using placeholder text
        await Page.GetByPlaceholder("Enter event name").FillAsync(eventName);
        await Page.GetByPlaceholder("Enter event location").FillAsync(location);
        
        // Fill date and time fields using datetime-local format
        await Page.Locator("input[type='datetime-local']").First.FillAsync(startDate.ToString("yyyy-MM-ddTHH:mm"));
        await Page.Locator("input[type='datetime-local']").Last.FillAsync(endDate.ToString("yyyy-MM-ddTHH:mm"));
        
        // Fill contact information
        await Page.GetByPlaceholder("Enter contact person name").FillAsync(contactPerson);
        await Page.GetByPlaceholder("Enter contact phone number").FillAsync(contactPhone);
        await Page.GetByPlaceholder("Enter contact email address").FillAsync(contactEmail);
        await Page.GetByPlaceholder("Enter event description (optional)").FillAsync(description);

        // Submit the form - click and wait for navigation or dialog to close
        var submitButton = Page.Locator("dialog, .modal, [role='dialog']").GetByRole(AriaRole.Button, new() { Name = "Create Event" });
        await submitButton.ClickAsync();
        
  
        // Wait for either navigation to details page or for errors to appear
        try
        {
            await Page.WaitForURLAsync(new Regex("/events/details/\\d+"), new() { Timeout = 10000 });
        }
        catch
        {
            // If navigation didn't happen, take a screenshot and check for validation errors
            await Page.ScreenshotAsync(new() { Path = $"error_screenshot_{DateTime.Now:yyyyMMddHHmmss}.png", FullPage = true });
            var errorMessages = await Page.Locator(".validation-message, .alert-danger, .text-danger").AllTextContentsAsync();
            var currentUrl = Page.Url;
            throw new Exception($"Failed to navigate to details page. Current URL: {currentUrl}. Validation errors: {string.Join(", ", errorMessages)}");
        }

        // Assert - Verify redirected to event details page
        await Expect(Page).ToHaveURLAsync(new Regex("/events/details/\\d+"));
        
        // Verify event information is displayed correctly
        await Expect(Page.GetByRole(AriaRole.Heading, new() { Name = eventName })).ToBeVisibleAsync();
        
        // Verify location
        await Expect(Page.Locator("text=" + location)).ToBeVisibleAsync();
        
        // Verify dates
        await Expect(Page.Locator($"text={startDate:dddd, MMMM dd, yyyy}").First).ToBeVisibleAsync();
        await Expect(Page.Locator($"text={startDate:HH:mm}").First).ToBeVisibleAsync();
        await Expect(Page.Locator($"text={endDate:HH:mm}").First).ToBeVisibleAsync();
        
        // Verify contact information
        await Expect(Page.Locator($"text={contactPerson}")).ToBeVisibleAsync();
        await Expect(Page.GetByRole(AriaRole.Link, new() { Name = contactPhone })).ToBeVisibleAsync();
        await Expect(Page.GetByRole(AriaRole.Link, new() { Name = contactEmail })).ToBeVisibleAsync();
        
        // Verify description
        await Expect(Page.Locator($"text={description}")).ToBeVisibleAsync();
        
        // Verify status badge
        await Expect(Page.Locator("text=Requested")).ToBeVisibleAsync();
    }

    [TestMethod]
    public async Task CreateNewEvent_WithMinimalData_DisplaysCorrectlyOnDetailsPage()
    {
        // Arrange - Navigate to Events page
        await Page.GotoAsync($"{BaseUrl}/events");
        await Expect(Page).ToHaveTitleAsync(new Regex("Events"));

        // Generate minimal test data
        var eventName = $"Minimal Event {DateTime.Now:yyyyMMddHHmmss}";
        var location = "City Hospital";
        var contactPerson = "John Smith";
        var contactPhone = "9876543210";
        var contactEmail = "john.smith@test.com";
        
        var startDate = DateTime.Now.Date.AddDays(1).AddHours(9);
        var endDate = startDate.AddHours(4);

        // Act - Click Create Event button
        await Page.GetByRole(AriaRole.Button, new() { Name = "Create Event" }).ClickAsync();
        
        // Wait for the create form to be visible
        await Expect(Page.GetByPlaceholder("Enter event name")).ToBeVisibleAsync();

        // Fill in required fields only using placeholder text
        await Page.GetByPlaceholder("Enter event name").FillAsync(eventName);
        await Page.GetByPlaceholder("Enter event location").FillAsync(location);
        
        // Fill date and time fields using datetime-local format
        await Page.Locator("input[type='datetime-local']").First.FillAsync(startDate.ToString("yyyy-MM-ddTHH:mm"));
        await Page.Locator("input[type='datetime-local']").Last.FillAsync(endDate.ToString("yyyy-MM-ddTHH:mm"));
        
        await Page.GetByPlaceholder("Enter contact person name").FillAsync(contactPerson);
        await Page.GetByPlaceholder("Enter contact phone number").FillAsync(contactPhone);
        await Page.GetByPlaceholder("Enter contact email address").FillAsync(contactEmail);

        // Submit the form - use the button within the dialog
        await Page.Locator("dialog, .modal").GetByRole(AriaRole.Button, new() { Name = "Create Event" }).ClickAsync();

        // Assert - Verify redirected to event details page
        await Expect(Page).ToHaveURLAsync(new Regex("/events/details/\\d+"));
        
        // Verify event heading
        await Expect(Page.GetByRole(AriaRole.Heading, new() { Name = eventName })).ToBeVisibleAsync();
        
        // Verify event information section is present
        await Expect(Page.GetByRole(AriaRole.Heading, new() { Name = "Event Information" })).ToBeVisibleAsync();
        
        // Verify location is displayed
        await Expect(Page.Locator($"text={location}")).ToBeVisibleAsync();
        
        // Verify contact person is displayed
        await Expect(Page.Locator($"text={contactPerson}")).ToBeVisibleAsync();
        
        // Verify duration is calculated and displayed
        await Expect(Page.Locator("text=4 hour(s), 0 minute(s)")).ToBeVisibleAsync();
        
        // Verify default shift is created
        await Expect(Page.GetByRole(AriaRole.Heading, new() { Name = "Event Shifts" })).ToBeVisibleAsync();
        await Expect(Page.GetByText("Default Shift", new() { Exact = true })).ToBeVisibleAsync();
    }

    [TestMethod]
    public async Task ViewExistingEventDetails_DisplaysAllEventInformation()
    {
        // Arrange - Navigate to Events page
        await Page.GotoAsync($"{BaseUrl}/events");
        await Expect(Page).ToHaveTitleAsync(new Regex("Events"));

        // Act - Click on View Details for the first event
        var viewDetailsButton = Page.GetByRole(AriaRole.Button, new() { Name = "View Details" }).First;
        await Expect(viewDetailsButton).ToBeVisibleAsync();
        await viewDetailsButton.ClickAsync();

        // Assert - Verify navigation to event details page
        await Page.WaitForURLAsync(new Regex("/events/details/\\d+"));
        await Expect(Page).ToHaveURLAsync(new Regex("/events/details/\\d+"));
        
        // Verify page has proper title
        await Expect(Page).ToHaveTitleAsync(new Regex("Event Details"));
        
        // Verify breadcrumb navigation is present
        await Expect(Page.GetByRole(AriaRole.Navigation, new() { Name = "breadcrumb" })).ToBeVisibleAsync();
        await Expect(Page.GetByRole(AriaRole.Link, new() { Name = "Events" }).First).ToBeVisibleAsync();
        
        // Verify Event Information section exists
        await Expect(Page.GetByRole(AriaRole.Heading, new() { Name = "Event Information" })).ToBeVisibleAsync();
        
        // Verify required fields are displayed (use First to avoid strict mode violation)
        await Expect(Page.Locator("text=LOCATION").First).ToBeVisibleAsync();
        await Expect(Page.Locator("text=START DATE & TIME").First).ToBeVisibleAsync();
        await Expect(Page.Locator("text=END DATE & TIME").First).ToBeVisibleAsync();
        await Expect(Page.Locator("text=DURATION").First).ToBeVisibleAsync();
        await Expect(Page.Locator("text=CONTACT PERSON").First).ToBeVisibleAsync();
        
        // Verify Statistics section exists
        await Expect(Page.GetByRole(AriaRole.Heading, new() { Name = "Statistics" })).ToBeVisibleAsync();
        await Expect(Page.Locator("text=Total Shifts")).ToBeVisibleAsync();
        await Expect(Page.Locator("text=Required Staff")).ToBeVisibleAsync();
        
        // Verify Event Shifts section exists
        await Expect(Page.GetByRole(AriaRole.Heading, new() { Name = "Event Shifts" })).ToBeVisibleAsync();
        
        // Verify action buttons are present
        await Expect(Page.GetByRole(AriaRole.Button, new() { Name = "Add Shift" })).ToBeVisibleAsync();
        await Expect(Page.GetByRole(AriaRole.Button, new() { Name = "Edit Event" })).ToBeVisibleAsync();
    }
}
