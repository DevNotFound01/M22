// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GCAttrtreeRefinePacket : IMessage<GCAttrtreeRefinePacket>
    {
        private static readonly MessageParser<GCAttrtreeRefinePacket> _parser = new MessageParser<GCAttrtreeRefinePacket>(() => new GCAttrtreeRefinePacket());
        
        public static MessageParser<GCAttrtreeRefinePacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GCAttrtreeRefinePacket() { OnConstruction(); }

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

        public GCAttrtreeRefinePacket Clone() { return new GCAttrtreeRefinePacket(this); }

        public GCAttrtreeRefinePacket(GCAttrtreeRefinePacket other) : this()
        {
            pos_ = other.pos_;
            refine_table_ = other.refine_table_;
        }

        public override bool Equals(object other) { return Equals(other as GCAttrtreeRefinePacket); }
        
        public bool Equals(GCAttrtreeRefinePacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GCAttrtreeRefinePacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
