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
            public static readonly Error InvalidSrid = new("Ride.InvalidSrid", "Locations must use SRID 4326.");
            public static readonly Error DepartureTimeInPast = new("Ride.DepartureTimeInPast", "A scheduled ride's departure time must be in the future.");
            public static readonly Error NoRideAppSelected = new("Ride.NoRideAppSelected", "At least one taxi app must be selected.");
            public static readonly Error NotSearching = new("Ride.NotSearching", "Only a ride that is searching can be matched.");
            public static readonly Error NotMatched = new("Ride.NotMatched", "Only a matched ride can do this.");
            public static readonly Error AlreadyFinished = new("Ride.AlreadyFinished", "A completed or cancelled ride cannot be cancelled.");
        }

        public static class MatchedRide
        {
            public static readonly Error SameRide = new("MatchedRide.SameRide", "A ride cannot be matched with itself.");
            public static readonly Error SameUser = new("MatchedRide.SameUser", "A user cannot be matched with their own ride.");
            public static readonly Error NotActive = new("MatchedRide.NotActive", "The match is not active.");
            public static readonly Error Cancelled = new("MatchedRide.Cancelled", "The match was cancelled.");
            public static readonly Error NotParticipant = new("MatchedRide.NotParticipant", "The user is not a participant of this match.");
        }

        public static class Receipt
        {
            public static readonly Error NothingToReplace = new("Receipt.NothingToReplace", "There is no receipt to replace.");
            public static readonly Error CorrectionWindowExpired = new("Receipt.CorrectionWindowExpired", "The receipt correction window has expired.");
        }

        public static class VerificationCode
        {
            public static readonly Error ExpiryInPast = new("VerificationCode.ExpiryInPast", "The code's expiry time must be in the future.");
            public static readonly Error NotUsable = new("VerificationCode.NotUsable", "This code can no longer be used.");
        }

        public static class Message
        {
            public static readonly Error TooLong = new("Message.TooLong", "The message is too long.");
        }
    }
}
