namespace Actividad_3_CRUD
{
    public class FormDamas : FormCatalogoBase
    {
        public FormDamas() : base("Damas", new string[,]
        {
            { "Zapato de tacón",     "$699" },
            { "Flat clásico",        "$449" },
            { "Sandalia casual",     "$399" },
            { "Bota alta",           "$899" },
            { "Tenis deportivo",     "$749" },
            { "Plataforma",          "$799" }
        })
        { }
    }
}