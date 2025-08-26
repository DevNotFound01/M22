// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GCWhisperPacket : IMessage<GCWhisperPacket>
    {
        private static readonly MessageParser<GCWhisperPacket> _parser = new MessageParser<GCWhisperPacket>(() => new GCWhisperPacket());
        
        public static MessageParser<GCWhisperPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GCWhisperPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint type_;
        public uint Type
        {
            get { return type_; }
            set { type_ = value; }
        }

        private int locale_;
        public int Locale
        {
            get { return locale_; }
            set { locale_ = value; }
        }

        private Google.Protobuf.ByteString name_from_;
        public Google.Protobuf.ByteString NameFrom
        {
            get { return name_from_; }
            set { name_from_ = value; }
        }

        private Google.Protobuf.ByteString message_;
        public Google.Protobuf.ByteString Message
        {
            get { return message_; }
            set { message_ = value; }
        }

        public GCWhisperPacket Clone() { return new GCWhisperPacket(this); }

        public GCWhisperPacket(GCWhisperPacket other) : this()
        {
            type_ = other.type_;
            locale_ = other.locale_;
            name_from_ = other.name_from_;
            message_ = other.message_;
        }

        public override bool Equals(object other) { return Equals(other as GCWhisperPacket); }
        
        public bool Equals(GCWhisperPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GCWhisperPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
