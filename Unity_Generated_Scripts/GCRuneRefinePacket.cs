// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GCRuneRefinePacket : IMessage<GCRuneRefinePacket>
    {
        private static readonly MessageParser<GCRuneRefinePacket> _parser = new MessageParser<GCRuneRefinePacket>(() => new GCRuneRefinePacket());
        
        public static MessageParser<GCRuneRefinePacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GCRuneRefinePacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint next_point_;
        public uint NextPoint
        {
            get { return next_point_; }
            set { next_point_ = value; }
        }

        private TRefineTable refine_table_;
        public TRefineTable RefineTable
        {
            get { return refine_table_; }
            set { refine_table_ = value; }
        }

        public GCRuneRefinePacket Clone() { return new GCRuneRefinePacket(this); }

        public GCRuneRefinePacket(GCRuneRefinePacket other) : this()
        {
            next_point_ = other.next_point_;
            refine_table_ = other.refine_table_;
        }

        public override bool Equals(object other) { return Equals(other as GCRuneRefinePacket); }
        
        public bool Equals(GCRuneRefinePacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GCRuneRefinePacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
