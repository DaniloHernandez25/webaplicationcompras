using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace webaplicationcompras
{
    public partial class _Default : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
        }

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                // Instancia correcta del servicio
                ServicioComprasExterno.WebService1SoapClient servicio =
                    new ServicioComprasExterno.WebService1SoapClient();

                // Datos del formulario
                string nombre = txtNombre.Text.Trim();
                string descripcion = txtDescripcion.Text.Trim();
                string valor = txtValor.Text.Trim();

                // Llamada al método (RETORNA VOID)
                servicio.CrearProducto(nombre, descripcion, valor);

                // Si no lanzó excepción, asumimos éxito
                Response.Write("<script>alert('Producto guardado correctamente');</script>");
                LimpiarCampos();
            }
            catch (Exception ex)
            {
                Response.Write("<script>alert('Error al guardar: " + ex.Message + "');</script>");
            }
        }
        protected void btnListar_Click(object sender, EventArgs e)
        {
            try
            {
                ServicioComprasExterno.WebService1SoapClient servicio =
                    new ServicioComprasExterno.WebService1SoapClient();

                // Llamar al método de listar
                var datos = servicio.ListarProducto();

                // Enlazar al GridView
                gvProductos.DataSource = datos;
                gvProductos.DataBind();
            }
            catch (Exception ex)
            {
                Response.Write("<script>alert('Error al listar: " + ex.Message + "');</script>");
            }
        }


        private void LimpiarCampos()
        {
            txtNombre.Text = "";
            txtDescripcion.Text = "";
            txtValor.Text = "";
        }
    }
}

