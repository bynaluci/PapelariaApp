namespace PapelariaApp.Util
{
    /// <summary>Utilitários para criar e formatar DataGridView.</summary>
    public static class Grades
    {
        public static DataGridView Criar()
        {
            return new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AllowUserToResizeRows = false,
                MultiSelect = false,
                RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = SystemColors.Window,
                BorderStyle = BorderStyle.None
            };
        }

        public static void Titulo(DataGridView grade, string propriedade, string titulo)
        {
            if (grade.Columns.Contains(propriedade))
                grade.Columns[propriedade].HeaderText = titulo;
        }

        public static void Formato(DataGridView grade, string propriedade, string formato)
        {
            if (grade.Columns.Contains(propriedade))
                grade.Columns[propriedade].DefaultCellStyle.Format = formato;
        }
    }
}
