// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GDSetEventFlagPacket : IMessage<GDSetEventFlagPacket>
    {
        private static readonly MessageParser<GDSetEventFlagPacket> _parser = new MessageParser<GDSetEventFlagPacket>(() => new GDSetEventFlagPacket());
        
        public static MessageParser<GDSetEventFlagPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GDSetEventFlagPacket() { OnConstruction(); }

        partial void OnConstruction();

        private Google.Protobuf.ByteString flag_name_;
        public Google.Protobuf.ByteString FlagName
        {
            get { return flag_name_; }
            set { flag_name_ = value; }
        }

        private int value_;
        public int Value
        {
            get { return value_; }
            set { value_ = value; }
        }

        private bool is_add_;
        public bool IsAdd
        {
            get { return is_add_; }
            set { is_add_ = value; }
        }

        public GDSetEventFlagPacket Clone() { return new GDSetEventFlagPacket(this); }

        public GDSetEventFlagPacket(GDSetEventFlagPacket other) : this()
        {
            flag_name_ = other.flag_name_;
            value_ = other.value_;
            is_add_ = other.is_add_;
        }

        public override bool Equals(object other) { return Equals(other as GDSetEventFlagPacket); }
        
        public bool Equals(GDSetEventFlagPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GDSetEventFlagPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
