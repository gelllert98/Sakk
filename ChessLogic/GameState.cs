using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChessLogic
{
    public class GameState
    {
        public Board Board { get; }
        public Player CurrentPlayer { get; private set; }
        public Result Result { get; private set; } = null;
        private int noCaptureOrPawnMoves = 0;
        private string stateString;
        private readonly Dictionary<string,int> stateHistory=new Dictionary<string,int>();
        public GameState(Player player,Board board)
        {
            CurrentPlayer = player;
            Board = board;
            stateString=new StateString(CurrentPlayer,board).ToString();
            stateHistory[stateString] = 1;
        }
        public IEnumerable<Move> LegalMovesForPiece(Position pos)
        {
            if (Board.IsEmpty(pos)|| Board[pos].Color!=CurrentPlayer)
            {
                return Enumerable.Empty<Move>();
            }
            Piece piece = Board[pos];
            IEnumerable<Move>moveCanditates= piece.GetMoves(pos, Board);
            return moveCanditates.Where(move=>move.IsLegal(Board));
        }
        public void MakeMove(Move move)
        {
            // en-passant / pawn skip reset az aktuális játékosra
            Board.SetPawnSkipPosition(CurrentPlayer, null);

            // lépés végrehajtása
            bool captureOrPawn = move.Execute(Board);

            // ✅ FONTOS: lépés után a következő játékos jön
            CurrentPlayer = CurrentPlayer.Opponent();

            // 50-lépés szabály + ismétlés számlálók
            if (captureOrPawn)
            {
                noCaptureOrPawnMoves = 0;
                stateHistory.Clear();
            }
            else
            {
                noCaptureOrPawnMoves++;
            }

            // állapot-string frissítés (ismétléshez)
            UpdateStateString();

            // ✅ MOST kell ellenőrizni a matt/pattot:
            // a CurrentPlayer az, akinek lépnie kellene
            CheckForGameOver();
        }

        public IEnumerable<Move> AllLegalMovesFor(Player player)
        {
            IEnumerable<Move> moveCandidates = Board.PiecePositionsFor(player).SelectMany(pos =>
            {
                Piece piece = Board[pos];
                return piece.GetMoves(pos, Board);
            });
            return moveCandidates.Where(move=>move.IsLegal(Board));
        }
        private void CheckForGameOver()
        {
            // CurrentPlayer = aki következik (akinek most kellene lépni)
            if (!AllLegalMovesFor(CurrentPlayer).Any())
            {
                if (Board.IsInCheck(CurrentPlayer))
                {
                    // ✅ MATT: sakkban van ÉS nincs legális lépése
                    Result = Result.Win(CurrentPlayer.Opponent(), EndReason.Checkmate);
                }
                else
                {
                    // ✅ PATT: nincs lépés, de nincs sakkban
                    Result = Result.Draw(EndReason.Stalemate);
                }

                return;
            }

            if (Board.InsufficientMaterial())
            {
                Result = Result.Draw(EndReason.InsufficientMaterial);
            }
            else if (FiftyMoveRule())
            {
                Result = Result.Draw(EndReason.FiftyMoveRule);
            }
            else if (ThreefoldRepetition())
            {
                Result = Result.Draw(EndReason.ThreefoldRepetition);
            }
        }

        public bool IsGameOver()
        {
            return Result != null;
        }
        private bool FiftyMoveRule()
        {
            int fullMoves = noCaptureOrPawnMoves / 2;
            return fullMoves == 50;
        }
        private void UpdateStateString()
        {
            stateString = new StateString(CurrentPlayer, Board).ToString();
            if (!stateHistory.ContainsKey(stateString))
            {
                stateHistory[stateString] = 1;
            }
            else
            {
                stateHistory[stateString]++;
            }
        }
        private bool ThreefoldRepetition()
        {
            return stateHistory[stateString] == 3;
        }
    }
}
