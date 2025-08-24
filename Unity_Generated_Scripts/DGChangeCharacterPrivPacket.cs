// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class DGChangeCharacterPrivPacket : IMessage<DGChangeCharacterPrivPacket>
    {
        private static readonly MessageParser<DGChangeCharacterPrivPacket> _parser = new MessageParser<DGChangeCharacterPrivPacket>(() => new DGChangeCharacterPrivPacket());
        
        public static MessageParser<DGChangeCharacterPrivPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public DGChangeCharacterPrivPacket() { OnConstruction(); }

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

        private bool log_;
        public bool Log
        {
            get { return log_; }
            set { log_ = value; }
        }

        public DGChangeCharacterPrivPacket Clone() { return new DGChangeCharacterPrivPacket(this); }

        public DGChangeCharacterPrivPacket(DGChangeCharacterPrivPacket other) : this()
        {
            type_ = other.type_;
            value_ = other.value_;
            pid_ = other.pid_;
            log_ = other.log_;
        }

        public override bool Equals(object other) { return Equals(other as DGChangeCharacterPrivPacket); }
        
        public bool Equals(DGChangeCharacterPrivPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(DGChangeCharacterPrivPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
