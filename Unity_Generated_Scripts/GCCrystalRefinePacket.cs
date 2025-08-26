// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GCCrystalRefinePacket : IMessage<GCCrystalRefinePacket>
    {
        private static readonly MessageParser<GCCrystalRefinePacket> _parser = new MessageParser<GCCrystalRefinePacket>(() => new GCCrystalRefinePacket());
        
        public static MessageParser<GCCrystalRefinePacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GCCrystalRefinePacket() { OnConstruction(); }

        partial void OnConstruction();

        private TItemPos crystal_cell_;
        public TItemPos CrystalCell
        {
            get { return crystal_cell_; }
            set { crystal_cell_ = value; }
        }

        private TItemPos scroll_cell_;
        public TItemPos ScrollCell
        {
            get { return scroll_cell_; }
            set { scroll_cell_ = value; }
        }

        private uint next_clarity_type_;
        public uint NextClarityType
        {
            get { return next_clarity_type_; }
            set { next_clarity_type_ = value; }
        }

        private uint next_clarity_level_;
        public uint NextClarityLevel
        {
            get { return next_clarity_level_; }
            set { next_clarity_level_ = value; }
        }

        private readonly Google.Protobuf.Collections.RepeatedField<TItemAttribute> next_attributes_ = new Google.Protobuf.Collections.RepeatedField<TItemAttribute>();
        public Google.Protobuf.Collections.RepeatedField<TItemAttribute> NextAttributes { get { return next_attributes_; } }

        private uint required_fragments_;
        public uint RequiredFragments
        {
            get { return required_fragments_; }
            set { required_fragments_ = value; }
        }

        public GCCrystalRefinePacket Clone() { return new GCCrystalRefinePacket(this); }

        public GCCrystalRefinePacket(GCCrystalRefinePacket other) : this()
        {
            crystal_cell_ = other.crystal_cell_;
            scroll_cell_ = other.scroll_cell_;
            next_clarity_type_ = other.next_clarity_type_;
            next_clarity_level_ = other.next_clarity_level_;
            next_attributes_.Add(other.next_attributes_);
            required_fragments_ = other.required_fragments_;
        }

        public override bool Equals(object other) { return Equals(other as GCCrystalRefinePacket); }
        
        public bool Equals(GCCrystalRefinePacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GCCrystalRefinePacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
