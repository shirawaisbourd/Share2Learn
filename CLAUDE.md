# Share2Learn — Claude Code Guide

## Project Overview

Share2Learn is a tutoring-session management app for students and mentors. Built with **.NET MAUI** targeting Android, iOS, macOS Catalyst, and Windows.

- **Framework:** .NET 10 / MAUI
- **Architecture:** MVVM using CommunityToolkit.Mvvm
- **Backend:** Firebase Realtime Database + Firebase Authentication
- **Root namespace:** `Share2Learn`
- **Project file:** `Share2Learn/Share2Learn.csproj`

---

## Folder Structure

```
Share2Learn/
├── Models/              AppUser.cs, Session.cs
├── Views/               All ContentPage XAML + code-behind pairs
├── ViewModels/          ObservableObject ViewModels + display-item helpers
├── Service/
│   ├── DBService/       IAppUserRepository, ISessionRepository, IAuthService
│   │   └── Firebase/    FirebaseUsersRepository, FirebaseSessionRepository, FirebaseAuthService
│   ├── IAppLogger.cs
│   └── LogService.cs
├── Helper/              FontHelper.cs (material icon codes)
├── App.xaml / App.xaml.cs
├── MauiProgram.cs       DI registration
└── CLAUDE.md
```

---

## Key Models

### AppUser (`Models/AppUser.cs`)
All fields nullable (Firebase deserialization safety).
```
Id, FirstName, LastName, Username, UserEmail, UserPassword
Role            "Student" | "Mentor"
Grade           Students only: "7th Grade" | "8th Grade" | "9th Grade" | "10th Grade"
Subjects        List<string>? — Mentors only
TeachableGrades List<string>? — Mentors only (same values as Grade)
UserMobile, RegDate, UBDate, IsAdmin
```

### AvailabilitySlot (`Models/AvailabilitySlot.cs`)
Mentor-created teaching slots, stored under `/availableSlots/{date}/{id}`.
```
Id, MentorId, MentorName, Subject
Grades      List<string>? — which student grade levels can book this slot
Date        "yyyy-MM-dd"
StartTime   "HH:mm"
EndTime     "HH:mm"
```

### Session (`Models/Session.cs`)
```
Id, UserId, Subject, ParticipantName, ParticipantId
Date          "yyyy-MM-dd"
Time          "HH:mm"
Status        "Confirmed" | "Pending" | null
```

---

## Dependency Injection (`MauiProgram.cs`)

All services are **singleton**; all ViewModels and Views are **transient**.

**Services:** `IAppLogger`, `IAuthService`, `IAppUserRepository`, `ISessionRepository`

**ViewModels:** `LandingViewModel`, `LoginViewModel`, `RegisterViewModel`, `MainViewModel`, `ProfileViewModel`, `CalendarViewModel`, `MentorCalendarViewModel`, `AddSlotViewModel`, `PendingRequestsViewModel`

**Views:** `LandingPage`, `LoginPage`, `RegisterPage`, `MainPage`, `ProfilePage`, `CalendarPage`, `MentorCalendarPage`, `AddSlotPage`, `PendingRequestsPage`

`BookingSentPage` is instantiated directly (no DI dependencies) after a student sends a booking request.

To add a new page+VM pair, register both in `MauiProgram.cs` in the respective methods.

---

## Session Storage in App

The signed-in user is stored on `App.CurrentUser` (type `AppUser?`) for the lifetime of the session. Access it anywhere via:
```csharp
var user = (Application.Current as App)?.CurrentUser;
```

---

## Navigation Pattern

- The app uses a single `NavigationPage` wrapping the root (`LandingPage`).
- **All pages** set `NavigationPage.HasNavigationBar="False"` — there is no system nav bar.
- Navigation is done manually in code-behind:
  ```csharp
  await Navigation.PushAsync(page);
  await Navigation.PopAsync();
  await Navigation.PopToRootAsync();
  // Replace root entirely:
  Application.Current!.Windows[0].Page = new NavigationPage(page);
  ```
- Pages are resolved from DI via `IPlatformApplication.Current!.Services.GetRequiredService<TPage>()`.

### Role-Based Calendar Routing
The Calendar tab checks `user.Role` before navigating:
- `"Mentor"` → `MentorCalendarPage`
- otherwise → `CalendarPage`

This check lives in `OnCalendarTapped` in both `MainPage.xaml.cs` and `ProfilePage.xaml.cs`.

---

## Custom Tab Bar

There is **no Shell or TabbedPage**. Every page that needs a tab bar builds it directly in XAML as a `VerticalStackLayout` docked to `Grid.Row="1"` (or Row="2" when there is also an action bar). The active tab is purple `#5C52D5`; inactive tabs are `#999`.

Standard tab bar snippet (copy-paste when adding a new page):
```xml
<VerticalStackLayout Grid.Row="..." BackgroundColor="White" Spacing="0">
    <BoxView HeightRequest="1" BackgroundColor="#E0E0E0" />
    <Grid ColumnDefinitions="*,*,*" Padding="0,8,0,10">
        <!-- Home -->
        <VerticalStackLayout Grid.Column="0" HorizontalOptions="Center" Spacing="2">
            <VerticalStackLayout.GestureRecognizers>
                <TapGestureRecognizer Tapped="OnHomeTapped" />
            </VerticalStackLayout.GestureRecognizers>
            <Label Text="&#x2302;" FontSize="24" TextColor="#999" HorizontalOptions="Center" />
            <Label Text="Home" FontSize="11" TextColor="#999" HorizontalOptions="Center" />
        </VerticalStackLayout>
        <!-- Calendar -->
        <VerticalStackLayout Grid.Column="1" HorizontalOptions="Center" Spacing="2">
            <VerticalStackLayout.GestureRecognizers>
                <TapGestureRecognizer Tapped="OnCalendarTapped" />
            </VerticalStackLayout.GestureRecognizers>
            <Label Text="&#x1F4C5;" FontSize="20" TextColor="#999" HorizontalOptions="Center" />
            <Label Text="Calendar" FontSize="11" TextColor="#999" HorizontalOptions="Center" />
        </VerticalStackLayout>
        <!-- Profile -->
        <VerticalStackLayout Grid.Column="2" HorizontalOptions="Center" Spacing="2">
            <VerticalStackLayout.GestureRecognizers>
                <TapGestureRecognizer Tapped="OnProfileTapped" />
            </VerticalStackLayout.GestureRecognizers>
            <Label Text="&#x1F464;" FontSize="20" TextColor="#999" HorizontalOptions="Center" />
            <Label Text="Profile" FontSize="11" TextColor="#999" HorizontalOptions="Center" />
        </VerticalStackLayout>
    </Grid>
</VerticalStackLayout>
```
Set the active tab's `TextColor` to `#5C52D5`.

---

## Design System

| Token | Value | Usage |
|---|---|---|
| Primary | `#5C52D5` | Buttons, active tab, today circle, accent |
| Background | `#F5F5F0` | Page background (student pages) |
| White | `White` | Cards, mentor pages, inputs |
| Card | `White` | Session cards, form sections |
| Input fill | `#EBEBEB` | Entry field backgrounds |
| Separator | `#E0E0E0` / `#EBEBEB` | BoxView dividers |
| Error | `#E53935` | Error text, Log out link |
| Success | `#2E7D32` | Success text, confirmed session time |
| Pending | `#E65100` | Pending session time |
| Text primary | `#1A1A1A` | Main body text |
| Text secondary | `#888` / `#999` | Subtitles, tab labels, section headers |

**Fonts registered:** `OpenSansRegular`, `OpenSansSemibold`, `MaterialIcons`

**Entry field pattern:**
```xml
<Border BackgroundColor="#EBEBEB" Stroke="Transparent" StrokeShape="RoundRectangle 8" Padding="12,4">
    <Entry Text="{Binding SomeProperty}" BackgroundColor="Transparent" FontSize="16" TextColor="#1A1A1A" />
</Border>
```

---

## MVVM Conventions

- ViewModels extend `ObservableObject` (CommunityToolkit).
- Use `[ObservableProperty]` for auto-generated properties (generates `PropertyName` from `_propertyName`).
- Use `[RelayCommand]` for auto-generated commands (generates `DoThingCommand` from `DoThing()`).
- When computed properties depend on an `[ObservableProperty]`, fire notifications manually in the `partial void OnXxxChanged` method:
  ```csharp
  partial void OnIsSelectedChanged(bool value)
  {
      OnPropertyChanged(nameof(ComputedColor));
  }
  ```
- Display-item classes (e.g., `SessionDisplayItem`, `MentorSessionDisplayItem`) are plain classes — not ObservableObject — used to shape data for the view.

---

## Date Formatting — Critical Rule

**Always pass `CultureInfo.InvariantCulture`** to any `DateTime.ToString()` call that produces user-visible text. The device locale may be Hebrew or another non-Latin script, which breaks month/day names.

```csharp
// CORRECT
date.ToString("MMMM yyyy", CultureInfo.InvariantCulture)
date.ToString("dddd, MMMM d", CultureInfo.InvariantCulture)
date.ToString("MMM d", CultureInfo.InvariantCulture)

// WRONG — locale-dependent, will display Hebrew on Israeli devices
date.ToString("MMMM yyyy")
```

Numeric-only formats like `"yyyy-MM-dd"` and `"HH:mm"` are locale-safe and don't need InvariantCulture.

---

## CollectionView Inside ScrollView

Placing a `CollectionView` inside a `ScrollView` requires a **fixed `HeightRequest`** on the CollectionView, otherwise it collapses or causes layout issues.

- The calendar grid always generates **42 cells** (6 rows × 7). Use `HeightRequest="290"` with `VerticalItemSpacing="2"`.
- For lists that grow dynamically (session lists, subject checkboxes), use **`BindableLayout` on a `VerticalStackLayout`** instead of a CollectionView — it auto-sizes within ScrollView.

```xml
<!-- Dynamic list inside ScrollView — use BindableLayout, NOT CollectionView -->
<VerticalStackLayout BindableLayout.ItemsSource="{Binding Items}" Spacing="10">
    <BindableLayout.ItemTemplate>
        <DataTemplate x:DataType="vm:MyItem">
            ...
        </DataTemplate>
    </BindableLayout.ItemTemplate>
</VerticalStackLayout>
```

---

## Command Binding Inside CollectionView DataTemplate

To bind a ViewModel command from inside a `CollectionView` DataTemplate, use `RelativeSource`:
```xml
<TapGestureRecognizer
    Command="{Binding Source={RelativeSource AncestorType={x:Type ContentPage}}, Path=BindingContext.SelectDayCommand}"
    CommandParameter="{Binding}" />
```
Do **not** use `x:DataType` on DataTemplates that contain `RelativeSource` bindings — it can conflict with compiled binding resolution.

For `BindableLayout` DataTemplates where RelativeSource is needed, prefer a code-behind event handler instead:
```csharp
private void OnItemTapped(object sender, TappedEventArgs e)
{
    if (sender is BindableObject bo && bo.BindingContext is MyItem item)
        _vm.DoSomething(item);
}
```

---

## User Roles

| Role | Calendar page | Profile Preferences shows |
|---|---|---|
| `"Student"` | `CalendarPage` | Grade level picker |
| `"Mentor"` | `MentorCalendarPage` | My subjects (expandable) + Grade levels I can teach (expandable) |

Role is set at registration and stored in Firebase under `users/{uid}/Role`.

---

## Validation Rules (match RegisterPage)

These rules are enforced in both `RegisterViewModel` and `ProfileViewModel.UpdateCommand`:

| Field | Rule |
|---|---|
| Username | Not null or whitespace |
| Email | Not null/whitespace AND contains `'@'` |
| Password | Not null/whitespace AND length ≥ 6 |

---

## Firebase Structure

```
/users/{uid}                    AppUser document
/sessions/{uid}/{id}            Session document (keyed by owner userId)
/availableSlots/{date}/{id}     AvailabilitySlot document (keyed by date)
```

`GetUpcomingSessionsAsync(userId)` returns sessions where `Date >= today`, ordered by Date then Time.

A confirmed booking is written under **both** the student's and the mentor's `/sessions` paths with the **same session ID**. This means `ApproveRequestAsync(mentorId, sessionId, studentId)` can patch the Status field under both paths using that shared key.

`GetAvailableSlotsForDateAsync(date)` fetches all mentor slots for a given date. Grade matching (student's `Grade` must be in slot's `Grades` list) is applied in `CalendarViewModel.ApplyFilter()`.

---

## Adding a New Page — Checklist

1. Create `Views/MyPage.xaml` + `Views/MyPage.xaml.cs`
2. Create `ViewModels/MyViewModel.cs`
3. Register both in `MauiProgram.cs` (`AddTransient`)
4. Set `NavigationPage.HasNavigationBar="False"` on the ContentPage
5. Add tab bar XAML if needed; wire `OnHomeTapped`, `OnCalendarTapped`, `OnProfileTapped` in code-behind
6. Use `CultureInfo.InvariantCulture` for all date formatting
