using System;
using System.Collections.Generic;
using System.Text;

namespace ShareRide.Domain.Errors
{
    public static class DomainErrors
    {

        //bunlar api için dönülecek hatalar için yazıldılar 
        public static class Ride
        {
            public static readonly Error InvalidSrid = Error.Validation("Ride.InvalidSrid", "Locations must use SRID 4326.");
            public static readonly Error DepartureTimeInPast = Error.Validation("Ride.DepartureTimeInPast", "A scheduled ride's departure time must be in the future.");
            public static readonly Error NoRideAppSelected = Error.Validation("Ride.NoRideAppSelected", "At least one taxi app must be selected.");
            public static readonly Error NotSearching = Error.Conflict("Ride.NotSearching", "Only a ride that is searching can be matched.");
            public static readonly Error NotMatched = Error.Conflict("Ride.NotMatched", "Only a matched ride can do this.");
            public static readonly Error AlreadyFinished = Error.Conflict("Ride.AlreadyFinished", "A completed or cancelled ride cannot be cancelled.");
        }

        public static class MatchedRide
        {
            public static readonly Error SameRide = Error.Validation("MatchedRide.SameRide", "A ride cannot be matched with itself.");
            public static readonly Error SameUser = Error.Validation("MatchedRide.SameUser", "A user cannot be matched with their own ride.");
            public static readonly Error NotActive = Error.Conflict("MatchedRide.NotActive", "The match is not active.");
            public static readonly Error Cancelled = Error.Conflict("MatchedRide.Cancelled", "The match was cancelled.");
            public static readonly Error NotParticipant = Error.Forbidden("MatchedRide.NotParticipant", "The user is not a participant of this match.");
        }

        public static class Receipt
        {
            public static readonly Error NothingToReplace = Error.Conflict("Receipt.NothingToReplace", "There is no receipt to replace.");
            public static readonly Error CorrectionWindowExpired = Error.Conflict("Receipt.CorrectionWindowExpired", "The receipt correction window has expired.");
        }

        public static class VerificationCode
        {
            public static readonly Error ExpiryInPast = Error.Validation("VerificationCode.ExpiryInPast", "The code's expiry time must be in the future.");
            public static readonly Error NotUsable = Error.Validation("VerificationCode.NotUsable", "This code can no longer be used.");
        }

        public static class Message
        {
            public static readonly Error TooLong = Error.Validation("Message.TooLong", "The message is too long.");
        }
    }
}
