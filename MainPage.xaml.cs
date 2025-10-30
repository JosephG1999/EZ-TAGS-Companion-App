namespace eztagscompanion
{
    public partial class MainPage : ContentPage
    {
        int count = 0;

        public MainPage()
        {
            InitializeComponent();
        }

        void healthPointsChanged(object sender, ValueChangedEventArgs args)
        {
            double value = args.NewValue;
            int valueInt = (int)value;
            healthPointsLabel.Text = String.Format("\t{0}", valueInt);
        }
    }

}
