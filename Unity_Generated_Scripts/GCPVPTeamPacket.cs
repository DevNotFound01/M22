// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GCPVPTeamPacket : IMessage<GCPVPTeamPacket>
    {
        private static readonly MessageParser<GCPVPTeamPacket> _parser = new MessageParser<GCPVPTeamPacket>(() => new GCPVPTeamPacket());
        
        public static MessageParser<GCPVPTeamPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GCPVPTeamPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint vid_;
        public uint Vid
        {
            get { return vid_; }
            set { vid_ = value; }
        }

        private int team_;
        public int Team
        {
            get { return team_; }
            set { team_ = value; }
        }

        public GCPVPTeamPacket Clone() { return new GCPVPTeamPacket(this); }

        public GCPVPTeamPacket(GCPVPTeamPacket other) : this()
        {
            vid_ = other.vid_;
            team_ = other.team_;
        }

        public override bool Equals(object other) { return Equals(other as GCPVPTeamPacket); }
        
        public bool Equals(GCPVPTeamPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GCPVPTeamPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
