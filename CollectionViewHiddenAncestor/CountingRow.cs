namespace CollectionViewHiddenAncestor;

/// <summary>An item template that counts how many rows the CollectionView creates and binds.</summary>
public class CountingRow : ContentView
{
	public static int Created;
	public static int Bound;

	readonly Label label = new() { Padding = new Thickness(8, 12) };

	public CountingRow()
	{
		Created++;
		Content = label;
	}

	protected override void OnBindingContextChanged()
	{
		base.OnBindingContextChanged();
		Bound++;
		label.Text = BindingContext as string;
	}
}
