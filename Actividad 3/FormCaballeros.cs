namespace Actividad_3_CRUD
{
    public class FormCaballeros : FormCatalogoBase
    {
        public FormCaballeros() : base("Caballeros", new string[,]
        {
            { "Zapato de vestir",  "$899" },
            { "Mocasín",           "$649" },
            { "Bota de piel",      "$999" },
            { "Tenis deportivo",   "$799" },
            { "Sandalia",          "$349" },
            { "Botín casual",      "$849" }
        })
        { }
    }
}