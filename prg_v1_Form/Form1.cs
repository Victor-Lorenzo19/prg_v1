using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace prg_v1_Form
{
    public partial class FrmInicio : Form
    {
        public FrmInicio()
        {
            InitializeComponent();
        }

        private void FrmInicio_Load(object sender, EventArgs e)
        {
            // Productos
            cmbProducto.Items.Add("Ibuprofeno");
            cmbProducto.Items.Add("Paracetamol");
            cmbProducto.Items.Add("Amoxicilina");
            cmbProducto.Items.Add("Quraplus");
            cmbProducto.Items.Add("Tafirol");
            cmbProducto.Items.Add("Buscapina");

            // Cantidades
            for (int i = 1; i <= 5; i++)
            {
                cmbCantidad.Items.Add(i);
            }

            // Configurar DataGridView
            dgvProductos.ColumnCount = 4;
            dgvProductos.Columns[0].Name = "Producto";
            dgvProductos.Columns[1].Name = "Precio";
            dgvProductos.Columns[2].Name = "Cantidad";
            dgvProductos.Columns[3].Name = "Subtotal";

            dgvProductos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvProductos.AllowUserToAddRows = false; // quita fila vacía al final
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            // Validar campos
            if (cmbProducto.SelectedItem == null || txtPrecio.Text == "" || cmbCantidad.SelectedItem == null)
            {
                MessageBox.Show("Complete todos los campos.");
                return;
            }

            // Validar precio numérico
            if (!int.TryParse(txtPrecio.Text, out int precio))
            {
                MessageBox.Show("Ingrese un precio válido.");
                return;
            }

            string producto = cmbProducto.SelectedItem.ToString();
            int cantidad = int.Parse(cmbCantidad.SelectedItem.ToString());
            int subtotal = precio * cantidad;

            // Agregar fila al DataGridView
            dgvProductos.Rows.Add(producto, precio, cantidad, subtotal);

            // Calcular total
            CalcularTotal();

            // Limpiar campos
            cmbProducto.SelectedIndex = -1;
            txtPrecio.Clear();
            cmbCantidad.SelectedIndex = -1;
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvProductos.SelectedRows.Count > 0)
            {
                dgvProductos.Rows.RemoveAt(dgvProductos.SelectedRows[0].Index);
                CalcularTotal();
            }
            else
            {
                MessageBox.Show("Seleccione una fila para eliminar.");
            }
        }

        private void CalcularTotal()
        {
            int total = 0;
            foreach (DataGridViewRow row in dgvProductos.Rows)
            {
                total += Convert.ToInt32(row.Cells[3].Value); // columna Subtotal
            }
            txtTotal.Text = total.ToString();
        }
    }
}
