using FluentResults;

namespace Game.Domain.Results;

public static class ChessGameErrors
{
    public static IError GameNotOngoing => 
        new Error("The game is not in progress.");

    public static IError PlayerNotInGame =>
        new Error("The player is not part of the game.");

    public static IError NotPlayersTurn =>
        new Error("It's not the player's turn.");

    public static IError DrawOfferAlreadyPending =>
        new Error("There is already a pending draw offer.");

    public static IError NoPendingDrawOffer =>
        new Error("There is no pending draw offer.");

    public static IError CannotAcceptOwnDrawOffer =>
        new Error("A player cannot accept their own draw offer.");
}
