using Xunit;

using TiendaApp;
namespace Tienda.tests;

public class Tienda
{
    [Fact]
    public void Calcular_Bien_ElPrecio_Cliente_Estandar_SinAntiguedad_Devuelve_90()
    {
        var c = new GestorVentas();
        c.TipoCliente = 1; 
        c.Antiguedad = 5;

        decimal resultado = c.CalcularTotal(100m, 1);

        Assert.Equal(90m, resultado);
    }
    [Fact]
    public void Calcular_Bien_ElPrecio_Cliente_Estandar_ConAntiguedad_Devuelve_90()
    {
        var c = new GestorVentas();
        c.TipoCliente = 1; 
        c.Antiguedad = 6;

        decimal resultado = c.CalcularTotal(100m, 1);

        Assert.Equal(90m, resultado);
    }
    [Fact]
    public void Calcular_Bien_ElPrecio_Cliente_Vip_SinAntiguedad_Devuelve_80()
    {
        var c = new GestorVentas();
        c.TipoCliente = 2; 
        c.Antiguedad = 1;

        decimal resultado = c.CalcularTotal(100m, 1);

        Assert.Equal(80m, resultado);
    }
    [Fact]
    public void Calcular_Bien_ElPrecio_Cliente_Vip_ConAntiguedadMayor_Devuelve_75()
    {
        var c = new GestorVentas();
        c.TipoCliente = 2;
        c.Antiguedad = 6;

        decimal resultado = c.CalcularTotal(100m, 1);

        Assert.Equal(75m, resultado);
    }
    [Fact]
    public void Comprovamso_salta_Error_Cantidad_Negativa()
    {
        var c = new GestorVentas();
        c.TipoCliente = 1;
        c.Antiguedad = 3;
        
        var excepcion = Assert.Throws<Exception>(()
            =>
        {
            c.CalcularTotal(100,0);
        });

        Assert.Equal("Error", excepcion.Message);

    }
    [Fact]
    public void Comprovamso_salta_Error_Precio_Negativa()
    {
        var c = new GestorVentas();
        c.TipoCliente = 1;
        c.Antiguedad = 3;
        
        var excepcion = Assert.Throws<Exception>(()
            =>
        {
            c.CalcularTotal(0,1);
        });

        Assert.Equal("Error", excepcion.Message);
        
    }
    [Fact]
    public void Comprovamso_salta_Error_Precio_Cantidad_Negativa()
    {
        var c = new GestorVentas();
        c.TipoCliente = 1;
        c.Antiguedad = 3;
        
        var excepcion = Assert.Throws<Exception>(()
            =>
        {
            c.CalcularTotal(0,0);
        });

        Assert.Equal("Error", excepcion.Message);
    }
}

