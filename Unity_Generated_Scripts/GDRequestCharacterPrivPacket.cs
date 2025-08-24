// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GDRequestCharacterPrivPacket : IMessage<GDRequestCharacterPrivPacket>
    {
        private static readonly MessageParser<GDRequestCharacterPrivPacket> _parser = new MessageParser<GDRequestCharacterPrivPacket>(() => new GDRequestCharacterPrivPacket());
        
        public static MessageParser<GDRequestCharacterPrivPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GDRequestCharacterPrivPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint type_;
        public uint Type
        {
            get { return type_; }
            set { type_ = value; }
        }

        private int value_;
        public int Value
        {
            get { return value_; }
            set { value_ = value; }
        }

        private uint pid_;
        public uint Pid
        {
            get { return pid_; }
            set { pid_ = value; }
        }

        public GDRequestCharacterPrivPacket Clone() { return new GDRequestCharacterPrivPacket(this); }

        public GDRequestCharacterPrivPacket(GDRequestCharacterPrivPacket other) : this()
        {
            type_ = other.type_;
            value_ = other.value_;
            pid_ = other.pid_;
        }

        public override bool Equals(object other) { return Equals(other as GDRequestCharacterPrivPacket); }
        
        public bool Equals(GDRequestCharacterPrivPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GDRequestCharacterPrivPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
