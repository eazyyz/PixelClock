namespace PixelClock;

public partial class MainPage : ContentPage
{

    public MainPage()
    {
        InitializeComponent();

        CreateGrid(HoursGrid, 24);
        CreateGrid(MinutesGrid, 60);
        CreateGrid(SecondsGrid, 60);

        Dispatcher.StartTimer(TimeSpan.FromSeconds(1), () =>
        {
            UpdateTime();
            return true;
        });
    }

    private void UpdateTime()
    {
        var now = DateTime.Now;
        int hours = now.Hour;
        int minutes = now.Minute;
        int seconds = now.Second;

        UpdateGrid(HoursGrid, hours);
        UpdateGrid(MinutesGrid, minutes);
        UpdateGrid(SecondsGrid, seconds);
    }

    private void CreateGrid(Grid grid, int count)
    {
        int columns = (int)Math.Ceiling(Math.Sqrt(count));
        int rows = (int)Math.Ceiling((double)count / columns);
        double cellSize = (grid.WidthRequest - (columns - 1) * grid.ColumnSpacing) / columns;

        for (int r = 0; r < rows; r++)
            grid.RowDefinitions.Add(new RowDefinition { Height = cellSize });
        for (int c = 0; c < columns; c++)
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = cellSize });

        for (int i = 0; i < count; i++)
        {
            var box = new BoxView
            {
                Style = (Style)Resources["PixelBoxStyle"]
            };
            grid.Children.Add(box);
            Grid.SetRow(box, i / columns);
            Grid.SetColumn(box, i % columns);
        }
    }

    private void UpdateGrid(Grid grid, int activeCount)
    {
        for (int i = 0; i < grid.Children.Count; i++)
        {
            var box = (BoxView)grid.Children[i];
            box.Color = i < activeCount ? Colors.LimeGreen : Colors.DarkGray;
        }
    }
}
