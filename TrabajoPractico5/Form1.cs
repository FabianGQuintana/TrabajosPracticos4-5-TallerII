using System;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using System.Collections.Generic;

namespace TrabajoPractico5
{
    public partial class Form1 : Form
    {
        // Carpeta donde se copian las fotos
        private readonly string fotosDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Fotos");

        // Referencia a la grilla (se detecta automáticamente)
        private DataGridView _grid;

        public Form1()
        {
            InitializeComponent();

            // --- Carpeta y PictureBox ---
            Directory.CreateDirectory(fotosDir);
            PBFoto.SizeMode = PictureBoxSizeMode.StretchImage;

            // --- OpenFileDialog ---
            openFileDialog1.Title = "Seleccione una foto";
            openFileDialog1.Filter = "Imágenes|*.jpg;*.jpeg;*.png;*.bmp";
            openFileDialog1.CheckFileExists = true;
            openFileDialog1.CheckPathExists = true;
            

            // --- Capitalizar Nombre/Apellido ---
            var tbNombre = FindCtrl<TextBox>("txtNombre");
            var tbApellido = FindCtrl<TextBox>("txtApellido");
            if (tbNombre != null) tbNombre.Leave += (s, e) => Capitalizar(tbNombre);
            if (tbApellido != null) tbApellido.Leave += (s, e) => Capitalizar(tbApellido);

            // --- Detectar y configurar DataGridView ---
            _grid = FindFirstGrid();
            if (_grid != null) ConfigurarDataGridView(_grid);

            // --- Cargar avatar por defecto si existe en /Fotos ---
            var avatar = Path.Combine(fotosDir, "avatar.jpg");
            if (File.Exists(avatar))
            {
                using var tmp = new Bitmap(avatar);
                PBFoto.Image = new Bitmap(tmp);
                var tbRuta = FindCtrl<TextBox>("txtFoto");
                if (tbRuta != null) tbRuta.Text = avatar;
            }
        }

        // ===================== PUNTO 4: Botón FOTO =====================
        private void BFoto_Click(object sender, EventArgs e)
        {
            if (openFileDialog1.ShowDialog(this) != DialogResult.OK) return;

            string source = openFileDialog1.FileName;
            string fileName = Path.GetFileName(source);
            string dest = Path.Combine(fotosDir, fileName);

            // Copiar a /Fotos (sobrescribe si ya existe)
            File.Copy(source, dest, true);

            // Mostrar ruta si existe txtFoto
            var rutaTb = this.Controls.Find("txtFoto", true).FirstOrDefault() as TextBox;
            if (rutaTb != null) rutaTb.Text = dest;

            // Cargar imagen sin bloquear archivo
            using (var bmpTemp = new Bitmap(dest))
                PBFoto.Image = new Bitmap(bmpTemp);
        }

        // ===================== Botón AGREGAR (fila en la grilla) =====================
        private void BAgregar_Click(object sender, EventArgs e)
        {
            if (_grid == null)
            {
                MessageBox.Show("No encuentro el DataGridView en el formulario.");
                return;
            }

            // Tomar controles (si faltan, se usan valores por defecto)
            var tbNombre = FindCtrl<TextBox>("txtNombre");
            var tbApellido = FindCtrl<TextBox>("txtApellido");
            var tbSaldo = FindCtrl<TextBox>("txtSaldo");
            var tbRuta = FindCtrl<TextBox>("txtFoto");
            var dtp = FindCtrl<DateTimePicker>("dtpFecha");

            string nombre = tbNombre?.Text?.Trim() ?? "";
            string apellido = tbApellido?.Text?.Trim() ?? "";
            string fecha = (dtp?.Value ?? DateTime.Today).ToShortDateString();
            string sexo = LeerSexo();
            string ruta = tbRuta?.Text ?? "";

            if (string.IsNullOrWhiteSpace(nombre) || string.IsNullOrWhiteSpace(apellido))
            {
                MessageBox.Show("Nombre y Apellido son obligatorios.");
                return;
            }
            if (!decimal.TryParse(tbSaldo?.Text, NumberStyles.Number, CultureInfo.CurrentCulture, out decimal saldo))
            {
                MessageBox.Show("Saldo inválido.");
                return;
            }

            // Copia de la imagen para no bloquear recursos
            Image img = PBFoto.Image != null ? new Bitmap(PBFoto.Image) : null;

            int rowIndex = _grid.Rows.Add(
                apellido,      // Apellido
                nombre,        // Nombre
                fecha,         // Fecha Nacimiento
                sexo,          // Sexo
                "Eliminar",    // Botón
                saldo,         // Saldo
                img,           // Foto
                ruta           // Ruta
            );

            // Pintar si saldo < 50
            PintarFilaPorSaldo(_grid.Rows[rowIndex], saldo);
        }

        // ===================== Configuración de la grilla =====================
        private void ConfigurarDataGridView(DataGridView dg)
        {
            dg.AllowUserToAddRows = false;
            dg.RowTemplate.Height = 64;

            if (dg.Columns.Count == 0)
            {
                var cApellido = new DataGridViewTextBoxColumn { Name = "Apellido", HeaderText = "Apellido", Width = 120 };
                var cNombre = new DataGridViewTextBoxColumn { Name = "Nombre", HeaderText = "Nombre", Width = 120 };
                var cFecha = new DataGridViewTextBoxColumn { Name = "Fecha", HeaderText = "Fecha Nacimiento", Width = 120 };
                var cSexo = new DataGridViewTextBoxColumn { Name = "Sexo", HeaderText = "Sexo", Width = 90 };
                var cEliminar = new DataGridViewButtonColumn { Name = "Eliminar", HeaderText = "Eliminar", Text = "Eliminar", UseColumnTextForButtonValue = true, Width = 90 };
                var cSaldo = new DataGridViewTextBoxColumn { Name = "Saldo", HeaderText = "Saldo", Width = 80 };
                var cFoto = new DataGridViewImageColumn { Name = "Foto", HeaderText = "Foto", ImageLayout = DataGridViewImageCellLayout.Stretch, Width = 90 };
                var cRuta = new DataGridViewTextBoxColumn { Name = "Ruta", HeaderText = "Ruta", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill };

                dg.Columns.AddRange(cApellido, cNombre, cFecha, cSexo, cEliminar, cSaldo, cFoto, cRuta);

                // Estilo de Apellido/Nombre (azul, itálica y subrayada)
                var f = new Font("Monotype Corsiva", 12, FontStyle.Italic | FontStyle.Underline);
                cApellido.DefaultCellStyle.Font = f;
                cNombre.DefaultCellStyle.Font = f;
                cApellido.DefaultCellStyle.ForeColor = Color.RoyalBlue;
                cNombre.DefaultCellStyle.ForeColor = Color.RoyalBlue;
            }

            // Eventos
            dg.CellContentClick -= Grid_CellContentClick;
            dg.CellContentClick += Grid_CellContentClick;

            dg.CellFormatting -= Grid_CellFormatting;
            dg.CellFormatting += Grid_CellFormatting;
        }

        private void Grid_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var dg = (DataGridView)sender;
            if (dg.Columns[e.ColumnIndex] is DataGridViewButtonColumn && dg.Columns[e.ColumnIndex].Name == "Eliminar")
            {
                if (MessageBox.Show("¿Desea eliminar este registro?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    dg.Rows.RemoveAt(e.RowIndex);
            }
        }

        private void Grid_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            var dg = (DataGridView)sender;
            if (dg.Columns[e.ColumnIndex].Name == "Saldo" && e.Value != null && decimal.TryParse(e.Value.ToString(), out var saldo))
            {
                PintarFilaPorSaldo(dg.Rows[e.RowIndex], saldo);
            }
        }

        private static void PintarFilaPorSaldo(DataGridViewRow row, decimal saldo)
        {
            if (saldo < 50m)
            {
                row.DefaultCellStyle.BackColor = Color.Red;
                row.DefaultCellStyle.ForeColor = Color.White;
            }
            else
            {
                row.DefaultCellStyle.BackColor = SystemColors.Window;
                row.DefaultCellStyle.ForeColor = SystemColors.ControlText;
            }
        }

        // ===================== Utilidades =====================
        private void Capitalizar(TextBox tb)
        {
            var s = (tb.Text ?? "").Trim();
            if (s.Length == 0) { tb.Text = s; return; }
            s = s.ToLower(CultureInfo.CurrentCulture);
            tb.Text = char.ToUpper(s[0], CultureInfo.CurrentCulture) + (s.Length > 1 ? s.Substring(1) : "");
        }

        private string LeerSexo()
        {
            // Primero por nombre
            var rbH = FindCtrl<RadioButton>("rbHombre") ?? FindCtrl<RadioButton>("RBHombre");
            var rbM = FindCtrl<RadioButton>("rbMujer") ?? FindCtrl<RadioButton>("RBMujer");

            // Luego por texto si no se encontraron
            if (rbH == null) rbH = AllChildren(this).OfType<RadioButton>()
                               .FirstOrDefault(r => r.Text.Trim().StartsWith("Hombre", StringComparison.OrdinalIgnoreCase));
            if (rbM == null) rbM = AllChildren(this).OfType<RadioButton>()
                               .FirstOrDefault(r => r.Text.Trim().StartsWith("Mujer", StringComparison.OrdinalIgnoreCase));

            if (rbH != null && rbH.Checked) return "Hombre";
            if (rbM != null && rbM.Checked) return "Mujer";
            return "—";
        }

        private T FindCtrl<T>(string name) where T : Control =>
            this.Controls.Find(name, true).FirstOrDefault() as T;

        private DataGridView FindFirstGrid()
        {
            // Busca por nombres comunes
            var byName = new[] { "DDatos", "dataGridView1", "dgvDatos", "Grid", "gridDatos" }
                         .Select(n => FindCtrl<DataGridView>(n))
                         .FirstOrDefault(g => g != null);
            if (byName != null) return byName;

            // O cualquier DataGridView en el árbol
            return AllChildren(this).OfType<DataGridView>().FirstOrDefault();
        }

        private static IEnumerable<Control> AllChildren(Control root)
        {
            foreach (Control c in root.Controls)
            {
                yield return c;
                foreach (var cc in AllChildren(c)) yield return cc;
            }
        }

        // ========== NO BORRAR: tus métodos vacíos ==========
        private void pictureBox1_Click(object sender, EventArgs e) { }
        private void button1_Click(object sender, EventArgs e) { }
        private void openFileDialog1_FileOk(object sender, System.ComponentModel.CancelEventArgs e) { }
    }
}
