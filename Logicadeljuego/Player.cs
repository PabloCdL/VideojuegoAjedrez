namespace Logicadeljuego
{
    public enum Player //almacena para ver quien gana y quien juega
    {
        ninguno, //quien gana
        blanco,
        negro
    }

    public static class PlayerExtensiones
    {
        public static Player oponente(this Player player)
        {
            return player switch
            {
                Player.blanco => Player.negro,
                Player.negro => Player.blanco,
                _ => Player.ninguno,
            };
        }
    }


}
