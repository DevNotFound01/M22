// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GGEventManagerTagTeamCreatePacket : IMessage<GGEventManagerTagTeamCreatePacket>
    {
        private static readonly MessageParser<GGEventManagerTagTeamCreatePacket> _parser = new MessageParser<GGEventManagerTagTeamCreatePacket>(() => new GGEventManagerTagTeamCreatePacket());
        
        public static MessageParser<GGEventManagerTagTeamCreatePacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GGEventManagerTagTeamCreatePacket() { OnConstruction(); }

        partial void OnConstruction();

        private readonly Google.Protobuf.Collections.RepeatedField<TEventManagerTagTeam> teams_ = new Google.Protobuf.Collections.RepeatedField<TEventManagerTagTeam>();
        public Google.Protobuf.Collections.RepeatedField<TEventManagerTagTeam> Teams { get { return teams_; } }

        public GGEventManagerTagTeamCreatePacket Clone() { return new GGEventManagerTagTeamCreatePacket(this); }

        public GGEventManagerTagTeamCreatePacket(GGEventManagerTagTeamCreatePacket other) : this()
        {
            teams_.Add(other.teams_);
        }

        public override bool Equals(object other) { return Equals(other as GGEventManagerTagTeamCreatePacket); }
        
        public bool Equals(GGEventManagerTagTeamCreatePacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GGEventManagerTagTeamCreatePacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
