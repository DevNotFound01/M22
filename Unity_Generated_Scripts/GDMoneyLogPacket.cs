// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GDMoneyLogPacket : IMessage<GDMoneyLogPacket>
    {
        private static readonly MessageParser<GDMoneyLogPacket> _parser = new MessageParser<GDMoneyLogPacket>(() => new GDMoneyLogPacket());
        
        public static MessageParser<GDMoneyLogPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GDMoneyLogPacket() { OnConstruction(); }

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

        private long gold_;
        public long Gold
        {
            get { return gold_; }
            set { gold_ = value; }
        }

        public GDMoneyLogPacket Clone() { return new GDMoneyLogPacket(this); }

        public GDMoneyLogPacket(GDMoneyLogPacket other) : this()
        {
            type_ = other.type_;
            vnum_ = other.vnum_;
            gold_ = other.gold_;
        }

        public override bool Equals(object other) { return Equals(other as GDMoneyLogPacket); }
        
        public bool Equals(GDMoneyLogPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GDMoneyLogPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
