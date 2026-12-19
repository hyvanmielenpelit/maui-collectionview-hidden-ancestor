# CollectionView inside a hidden parent creates all its items on iOS

A minimal reproduction for .NET MAUI 11.0.20 (`Microsoft.Maui.Controls` 11.0.20, .NET SDK 11.0.101, pinned in `global.json`).

On iOS, a `CollectionView` that has been laid out once and is then filled while one of its ancestors is hidden creates a view for every item at once. On Android it creates none until the parent is shown again.

Reported as https://github.com/dotnet/maui/issues/42081. It seems to be fixed on `main` by https://github.com/dotnet/maui/pull/41501, which is not in .NET 11 yet.

The project is the stock `dotnet new maui` template. Only these files changed:

- `CollectionViewHiddenAncestor/MainPage.xaml` and `MainPage.xaml.cs`: the test.
- `CollectionViewHiddenAncestor/CountingRow.cs`: an item template (a `ContentView` with a `Label`) that counts how many rows are created and bound.
- `CollectionViewHiddenAncestor/CollectionViewHiddenAncestor.csproj`: `Microsoft.Maui.Controls` pinned to 11.0.20.

## Running it

1. Build `CollectionViewHiddenAncestor` for iOS in Release and run it on an iPhone.
2. Wait about three seconds. The app runs by itself and needs no input:
   1. it lays the empty `CollectionView` out while its parent `ContentView` is visible;
   2. it hides the parent;
   3. it sets `ItemsSource` to 300 strings;
   4. one second later it shows the parent again.
3. Read the results on the screen. They are also written to the console with the prefix `[CollectionViewHiddenAncestor]`, and to `repro-log.txt` in the app's cache directory.

## Results

Android 17, Google Pixel 6a, Release (as expected):

```text
Laid out while visible: list 371x300, rows created 0
Filled with 300 items while hidden: rows created 0, bound 0; the UI thread was free again after 25 ms
1 s later, still hidden: rows created 0, bound 0
1 s after showing: rows created 7, bound 7
```

iOS 27.2.1, iPhone 11 (`iPhone12,1`), Release (the bug: every item is created while the parent is hidden):

```text
Laid out while visible: list 335x300, rows created 0
Filled with 300 items while hidden: rows created 300, bound 300; the UI thread was free again after 911 ms
1 s later, still hidden: rows created 300, bound 300
1 s after showing: rows created 300, bound 300
```
