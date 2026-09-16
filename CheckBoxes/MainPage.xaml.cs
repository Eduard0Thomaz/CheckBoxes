namespace CheckBoxes
{
    public partial class MainPage : ContentPage
    {
        private List<CheckBox> listaCheckboxes = new List<CheckBox>();

        public MainPage()
        {
            InitializeComponent();
            AtualizarContador();
        }

        private void OnAdicionarClicked(object sender, EventArgs e)
        {

            // CheckBox
            CheckBox chk = new CheckBox();
            chk.CheckedChanged += (s, args) =>
            {
                // Transparencia da label
                Label labelAssociada = (Label)((HorizontalStackLayout)chk.Parent).Children[1];
                if (chk.IsChecked)
                {
                    labelAssociada.TextDecorations = TextDecorations.Strikethrough;
                    labelAssociada.TextColor = Colors.Gray;
                }
                else
                {
                    labelAssociada.TextDecorations = TextDecorations.None;
                    labelAssociada.TextColor = Colors.Black;
                }
                AtualizarContador();
            };
            listaCheckboxes.Add(chk);
            
            Label lbl = new Label
            {
                Text = txtTarefa.Text,
                VerticalTextAlignment = TextAlignment.Center,
                FontSize = 16
            };

            HorizontalStackLayout linhaTarefa = new HorizontalStackLayout
            {
                Spacing = 10,
                Children = { chk, lbl }
            };

            layoutTarefas.Children.Add(linhaTarefa);

            txtTarefa.Text = string.Empty;
            AtualizarContador();
        }

        private void AtualizarContador()
        {
            int totalTarefas = listaCheckboxes.Count;
            int concluidas = 0;

            foreach (var chk in listaCheckboxes)
            {
                if (chk.IsChecked)
                {
                    concluidas++;
                }
            }

            lbContador.Text = $"{concluidas} de {totalTarefas} tarefas concluídas";
        }
    }
}