// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GGTeamChatPacket : IMessage<GGTeamChatPacket>
    {
        private static readonly MessageParser<GGTeamChatPacket> _parser = new MessageParser<GGTeamChatPacket>(() => new GGTeamChatPacket());
        
        public static MessageParser<GGTeamChatPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GGTeamChatPacket() { OnConstruction(); }

        partial void OnConstruction();

        private Google.Protobuf.ByteString text_;
        public Google.Protobuf.ByteString Text
        {
            get { return text_; }
            set { text_ = value; }
        }

        public GGTeamChatPacket Clone() { return new GGTeamChatPacket(this); }

        public GGTeamChatPacket(GGTeamChatPacket other) : this()
        {
            text_ = other.text_;
        }

        public override bool Equals(object other) { return Equals(other as GGTeamChatPacket); }
        
        public bool Equals(GGTeamChatPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GGTeamChatPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
