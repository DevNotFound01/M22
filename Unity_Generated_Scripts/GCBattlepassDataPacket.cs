// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GCBattlepassDataPacket : IMessage<GCBattlepassDataPacket>
    {
        private static readonly MessageParser<GCBattlepassDataPacket> _parser = new MessageParser<GCBattlepassDataPacket>(() => new GCBattlepassDataPacket());
        
        public static MessageParser<GCBattlepassDataPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GCBattlepassDataPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint index_;
        public uint Index
        {
            get { return index_; }
            set { index_ = value; }
        }

        private TBattlepassData data_;
        public TBattlepassData Data
        {
            get { return data_; }
            set { data_ = value; }
        }

        public GCBattlepassDataPacket Clone() { return new GCBattlepassDataPacket(this); }

        public GCBattlepassDataPacket(GCBattlepassDataPacket other) : this()
        {
            index_ = other.index_;
            data_ = other.data_;
        }

        public override bool Equals(object other) { return Equals(other as GCBattlepassDataPacket); }
        
        public bool Equals(GCBattlepassDataPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GCBattlepassDataPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
