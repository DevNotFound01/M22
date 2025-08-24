// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GDBlockChatPacket : IMessage<GDBlockChatPacket>
    {
        private static readonly MessageParser<GDBlockChatPacket> _parser = new MessageParser<GDBlockChatPacket>(() => new GDBlockChatPacket());
        
        public static MessageParser<GDBlockChatPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GDBlockChatPacket() { OnConstruction(); }

        partial void OnConstruction();

        private Google.Protobuf.ByteString name_;
        public Google.Protobuf.ByteString Name
        {
            get { return name_; }
            set { name_ = value; }
        }

        private int duration_;
        public int Duration
        {
            get { return duration_; }
            set { duration_ = value; }
        }

        public GDBlockChatPacket Clone() { return new GDBlockChatPacket(this); }

        public GDBlockChatPacket(GDBlockChatPacket other) : this()
        {
            name_ = other.name_;
            duration_ = other.duration_;
        }

        public override bool Equals(object other) { return Equals(other as GDBlockChatPacket); }
        
        public bool Equals(GDBlockChatPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GDBlockChatPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
