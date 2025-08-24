// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GGShoutPacket : IMessage<GGShoutPacket>
    {
        private static readonly MessageParser<GGShoutPacket> _parser = new MessageParser<GGShoutPacket>(() => new GGShoutPacket());
        
        public static MessageParser<GGShoutPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GGShoutPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint empire_;
        public uint Empire
        {
            get { return empire_; }
            set { empire_ = value; }
        }

        private Google.Protobuf.ByteString text_;
        public Google.Protobuf.ByteString Text
        {
            get { return text_; }
            set { text_ = value; }
        }

        public GGShoutPacket Clone() { return new GGShoutPacket(this); }

        public GGShoutPacket(GGShoutPacket other) : this()
        {
            empire_ = other.empire_;
            text_ = other.text_;
        }

        public override bool Equals(object other) { return Equals(other as GGShoutPacket); }
        
        public bool Equals(GGShoutPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GGShoutPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
