// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GCRefineInformationPacket : IMessage<GCRefineInformationPacket>
    {
        private static readonly MessageParser<GCRefineInformationPacket> _parser = new MessageParser<GCRefineInformationPacket>(() => new GCRefineInformationPacket());
        
        public static MessageParser<GCRefineInformationPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GCRefineInformationPacket() { OnConstruction(); }

        partial void OnConstruction();

        private TItemPos pos_;
        public TItemPos Pos
        {
            get { return pos_; }
            set { pos_ = value; }
        }

        private uint type_;
        public uint Type
        {
            get { return type_; }
            set { type_ = value; }
        }

        private uint src_vnum_;
        public uint SrcVnum
        {
            get { return src_vnum_; }
            set { src_vnum_ = value; }
        }

        private uint result_vnum_;
        public uint ResultVnum
        {
            get { return result_vnum_; }
            set { result_vnum_ = value; }
        }

        private TRefineTable refine_table_;
        public TRefineTable RefineTable
        {
            get { return refine_table_; }
            set { refine_table_ = value; }
        }

        private bool can_fast_refine_;
        public bool CanFastRefine
        {
            get { return can_fast_refine_; }
            set { can_fast_refine_ = value; }
        }

        private ulong cost_;
        public ulong Cost
        {
            get { return cost_; }
            set { cost_ = value; }
        }

        private uint prob_;
        public uint Prob
        {
            get { return prob_; }
            set { prob_ = value; }
        }

        public GCRefineInformationPacket Clone() { return new GCRefineInformationPacket(this); }

        public GCRefineInformationPacket(GCRefineInformationPacket other) : this()
        {
            pos_ = other.pos_;
            type_ = other.type_;
            src_vnum_ = other.src_vnum_;
            result_vnum_ = other.result_vnum_;
            refine_table_ = other.refine_table_;
            can_fast_refine_ = other.can_fast_refine_;
            cost_ = other.cost_;
            prob_ = other.prob_;
        }

        public override bool Equals(object other) { return Equals(other as GCRefineInformationPacket); }
        
        public bool Equals(GCRefineInformationPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GCRefineInformationPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
