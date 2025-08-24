// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GGTeamlerStatusPacket : IMessage<GGTeamlerStatusPacket>
    {
        private static readonly MessageParser<GGTeamlerStatusPacket> _parser = new MessageParser<GGTeamlerStatusPacket>(() => new GGTeamlerStatusPacket());
        
        public static MessageParser<GGTeamlerStatusPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GGTeamlerStatusPacket() { OnConstruction(); }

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

        private int language_;
        public int Language
        {
            get { return language_; }
            set { language_ = value; }
        }

        public GGTeamlerStatusPacket Clone() { return new GGTeamlerStatusPacket(this); }

        public GGTeamlerStatusPacket(GGTeamlerStatusPacket other) : this()
        {
            name_ = other.name_;
            is_online_ = other.is_online_;
            language_ = other.language_;
        }

        public override bool Equals(object other) { return Equals(other as GGTeamlerStatusPacket); }
        
        public bool Equals(GGTeamlerStatusPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GGTeamlerStatusPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
