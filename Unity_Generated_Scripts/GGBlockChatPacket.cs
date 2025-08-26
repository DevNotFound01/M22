// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GGBlockChatPacket : IMessage<GGBlockChatPacket>
    {
        private static readonly MessageParser<GGBlockChatPacket> _parser = new MessageParser<GGBlockChatPacket>(() => new GGBlockChatPacket());
        
        public static MessageParser<GGBlockChatPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GGBlockChatPacket() { OnConstruction(); }

        partial void OnConstruction();

        private Google.Protobuf.ByteString name_;
        public Google.Protobuf.ByteString Name
        {
            get { return name_; }
            set { name_ = value; }
        }

        private int block_duration_;
        public int BlockDuration
        {
            get { return block_duration_; }
            set { block_duration_ = value; }
        }

        public GGBlockChatPacket Clone() { return new GGBlockChatPacket(this); }

        public GGBlockChatPacket(GGBlockChatPacket other) : this()
        {
            name_ = other.name_;
            block_duration_ = other.block_duration_;
        }

        public override bool Equals(object other) { return Equals(other as GGBlockChatPacket); }
        
        public bool Equals(GGBlockChatPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GGBlockChatPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
