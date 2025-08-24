// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GCTargetMonsterInfoPacket : IMessage<GCTargetMonsterInfoPacket>
    {
        private static readonly MessageParser<GCTargetMonsterInfoPacket> _parser = new MessageParser<GCTargetMonsterInfoPacket>(() => new GCTargetMonsterInfoPacket());
        
        public static MessageParser<GCTargetMonsterInfoPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GCTargetMonsterInfoPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint race_num_;
        public uint RaceNum
        {
            get { return race_num_; }
            set { race_num_ = value; }
        }

        private readonly Google.Protobuf.Collections.RepeatedField<TTargetMonsterDropInfoTable> drops_ = new Google.Protobuf.Collections.RepeatedField<TTargetMonsterDropInfoTable>();
        public Google.Protobuf.Collections.RepeatedField<TTargetMonsterDropInfoTable> Drops { get { return drops_; } }

        public GCTargetMonsterInfoPacket Clone() { return new GCTargetMonsterInfoPacket(this); }

        public GCTargetMonsterInfoPacket(GCTargetMonsterInfoPacket other) : this()
        {
            race_num_ = other.race_num_;
            drops_.Add(other.drops_);
        }

        public override bool Equals(object other) { return Equals(other as GCTargetMonsterInfoPacket); }
        
        public bool Equals(GCTargetMonsterInfoPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GCTargetMonsterInfoPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
