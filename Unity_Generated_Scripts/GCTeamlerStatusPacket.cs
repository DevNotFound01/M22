// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GCTeamlerStatusPacket : IMessage<GCTeamlerStatusPacket>
    {
        private static readonly MessageParser<GCTeamlerStatusPacket> _parser = new MessageParser<GCTeamlerStatusPacket>(() => new GCTeamlerStatusPacket());
        
        public static MessageParser<GCTeamlerStatusPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GCTeamlerStatusPacket() { OnConstruction(); }

        partial void OnConstruction();

        private Google.Protobuf.ByteString name_;
        public Google.Protobuf.ByteString Name
        {
            get { return name_; }
            set { name_ = value; }
        }

        private bool is_online_;
        public bool IsOnline
        {
            get { return is_online_; }
            set { is_online_ = value; }
        }

        public GCTeamlerStatusPacket Clone() { return new GCTeamlerStatusPacket(this); }

        public GCTeamlerStatusPacket(GCTeamlerStatusPacket other) : this()
        {
            name_ = other.name_;
            is_online_ = other.is_online_;
        }

        public override bool Equals(object other) { return Equals(other as GCTeamlerStatusPacket); }
        
        public bool Equals(GCTeamlerStatusPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GCTeamlerStatusPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
