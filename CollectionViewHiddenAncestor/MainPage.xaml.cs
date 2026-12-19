using System.Diagnostics;
using System.Text;

namespace CollectionViewHiddenAncestor;

/// <summary>
/// Runs by itself: lays the CollectionView out while its container is visible, hides the container,
/// fills the list with ItemCount items, and reports how many rows were created while hidden,
/// and again after the container is shown. The results go to the screen, to the console,
/// and to repro-log.txt in the app's cache directory.
/// </summary>
public partial class MainPage : ContentPage
{
	const int ItemCount = 300;

	readonly StringBuilder log = new();
	bool started;

	public MainPage()
	{
		InitializeComponent();
		List.ItemTemplate = new DataTemplate(() => new CountingRow());
		Loaded += OnLoaded;
	}

	async void OnLoaded(object? sender, EventArgs e)
	{
		if (started)
			return;
		started = true;
		try
		{
			Log($"{DeviceInfo.Platform} {DeviceInfo.VersionString}, {DeviceInfo.Model}");

			// 1. The empty list is laid out while its container is visible
			await Task.Delay(500);
			Log($"Laid out while visible: list {List.Width:F0}x{List.Height:F0}, rows created {CountingRow.Created}");

			// 2. The container is hidden
			Panel.IsVisible = false;
			await Task.Delay(500);

			// 3. The list is filled while its container is hidden
			Stopwatch stopwatch = Stopwatch.StartNew();
			List.ItemsSource = Enumerable.Range(1, ItemCount).Select(i => $"Item {i}").ToList();
			await Task.Delay(16);
			double nextCallbackMs = stopwatch.Elapsed.TotalMilliseconds;
			Log($"Filled with {ItemCount} items while hidden: rows created {CountingRow.Created}, bound {CountingRow.Bound}; "
				+ $"the UI thread was free again after {nextCallbackMs:F0} ms");

			await Task.Delay(1000);
			Log($"1 s later, still hidden: rows created {CountingRow.Created}, bound {CountingRow.Bound}");

			// 4. The container is shown again
			Panel.IsVisible = true;
			await Task.Delay(1000);
			Log($"1 s after showing: rows created {CountingRow.Created}, bound {CountingRow.Bound}");
			Log("Done");
		}
		catch (Exception ex)
		{
			Log("Failed: " + ex);
		}
	}

	void Log(string line)
	{
		log.AppendLine(line);
		Console.WriteLine("[CollectionViewHiddenAncestor] " + line);
		StatusLabel.Text = log.ToString();
		try
		{
			File.WriteAllText(Path.Combine(FileSystem.CacheDirectory, "repro-log.txt"), log.ToString());
		}
		catch (Exception ex)
		{
			Console.WriteLine("[CollectionViewHiddenAncestor] Could not write the log file: " + ex.Message);
		}
	}
}
