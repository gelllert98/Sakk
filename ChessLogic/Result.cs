namespace ChessLogic
{
    public class Result
    {
        public Player Winner { get; }
        public EndReason Reason { get; }

        public Result(Player winner, EndReason reason)
        {
            Winner = winner;
            Reason = reason;
        }

        // ✅ EZ KELL: 2 paraméteres Win
        public static Result Win(Player winner, EndReason reason)
        {
            return new Result(winner, reason);
        }

        // (opcionális) maradhat: 1 paraméteres Win -> alapból matt
        public static Result Win(Player winner)
        {
            return new Result(winner, EndReason.Checkmate);
        }

        public static Result Draw(EndReason reason)
        {
            return new Result(Player.None, reason);
        }
    }
}
