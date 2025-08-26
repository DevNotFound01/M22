// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class DGSetEventFlagPacket : IMessage<DGSetEventFlagPacket>
    {
        private static readonly MessageParser<DGSetEventFlagPacket> _parser = new MessageParser<DGSetEventFlagPacket>(() => new DGSetEventFlagPacket());
        
        public static MessageParser<DGSetEventFlagPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public DGSetEventFlagPacket() { OnConstruction(); }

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

        public DGSetEventFlagPacket Clone() { return new DGSetEventFlagPacket(this); }

        public DGSetEventFlagPacket(DGSetEventFlagPacket other) : this()
        {
            flag_name_ = other.flag_name_;
            value_ = other.value_;
        }

        public override bool Equals(object other) { return Equals(other as DGSetEventFlagPacket); }
        
        public bool Equals(DGSetEventFlagPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(DGSetEventFlagPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
