// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class CGTargetMonsterDropInfoPacket : IMessage<CGTargetMonsterDropInfoPacket>
    {
        private static readonly MessageParser<CGTargetMonsterDropInfoPacket> _parser = new MessageParser<CGTargetMonsterDropInfoPacket>(() => new CGTargetMonsterDropInfoPacket());
        
        public static MessageParser<CGTargetMonsterDropInfoPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public CGTargetMonsterDropInfoPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint race_num_;
        public uint RaceNum
        {
            get { return race_num_; }
            set { race_num_ = value; }
        }

        public CGTargetMonsterDropInfoPacket Clone() { return new CGTargetMonsterDropInfoPacket(this); }

        public CGTargetMonsterDropInfoPacket(CGTargetMonsterDropInfoPacket other) : this()
        {
            race_num_ = other.race_num_;
        }

        public override bool Equals(object other) { return Equals(other as CGTargetMonsterDropInfoPacket); }
        
        public bool Equals(CGTargetMonsterDropInfoPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(CGTargetMonsterDropInfoPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
