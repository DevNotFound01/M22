// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class DGMoneyLogPacket : IMessage<DGMoneyLogPacket>
    {
        private static readonly MessageParser<DGMoneyLogPacket> _parser = new MessageParser<DGMoneyLogPacket>(() => new DGMoneyLogPacket());
        
        public static MessageParser<DGMoneyLogPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public DGMoneyLogPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint type_;
        public uint Type
        {
            get { return type_; }
            set { type_ = value; }
        }

        private uint vnum_;
        public uint Vnum
        {
            get { return vnum_; }
            set { vnum_ = value; }
        }

        private ulong gold_;
        public ulong Gold
        {
            get { return gold_; }
            set { gold_ = value; }
        }

        public DGMoneyLogPacket Clone() { return new DGMoneyLogPacket(this); }

        public DGMoneyLogPacket(DGMoneyLogPacket other) : this()
        {
            type_ = other.type_;
            vnum_ = other.vnum_;
            gold_ = other.gold_;
        }

        public override bool Equals(object other) { return Equals(other as DGMoneyLogPacket); }
        
        public bool Equals(DGMoneyLogPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(DGMoneyLogPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
