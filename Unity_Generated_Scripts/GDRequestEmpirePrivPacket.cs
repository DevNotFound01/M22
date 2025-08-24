// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GDRequestEmpirePrivPacket : IMessage<GDRequestEmpirePrivPacket>
    {
        private static readonly MessageParser<GDRequestEmpirePrivPacket> _parser = new MessageParser<GDRequestEmpirePrivPacket>(() => new GDRequestEmpirePrivPacket());
        
        public static MessageParser<GDRequestEmpirePrivPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GDRequestEmpirePrivPacket() { OnConstruction(); }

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

        private uint empire_;
        public uint Empire
        {
            get { return empire_; }
            set { empire_ = value; }
        }

        private uint duration_sec_;
        public uint DurationSec
        {
            get { return duration_sec_; }
            set { duration_sec_ = value; }
        }

        public GDRequestEmpirePrivPacket Clone() { return new GDRequestEmpirePrivPacket(this); }

        public GDRequestEmpirePrivPacket(GDRequestEmpirePrivPacket other) : this()
        {
            type_ = other.type_;
            value_ = other.value_;
            empire_ = other.empire_;
            duration_sec_ = other.duration_sec_;
        }

        public override bool Equals(object other) { return Equals(other as GDRequestEmpirePrivPacket); }
        
        public bool Equals(GDRequestEmpirePrivPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GDRequestEmpirePrivPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
