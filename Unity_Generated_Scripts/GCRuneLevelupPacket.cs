// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GCRuneLevelupPacket : IMessage<GCRuneLevelupPacket>
    {
        private static readonly MessageParser<GCRuneLevelupPacket> _parser = new MessageParser<GCRuneLevelupPacket>(() => new GCRuneLevelupPacket());
        
        public static MessageParser<GCRuneLevelupPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GCRuneLevelupPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint pos_;
        public uint Pos
        {
            get { return pos_; }
            set { pos_ = value; }
        }

        private TRefineTable refine_table_;
        public TRefineTable RefineTable
        {
            get { return refine_table_; }
            set { refine_table_ = value; }
        }

        public GCRuneLevelupPacket Clone() { return new GCRuneLevelupPacket(this); }

        public GCRuneLevelupPacket(GCRuneLevelupPacket other) : this()
        {
            pos_ = other.pos_;
            refine_table_ = other.refine_table_;
        }

        public override bool Equals(object other) { return Equals(other as GCRuneLevelupPacket); }
        
        public bool Equals(GCRuneLevelupPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GCRuneLevelupPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
