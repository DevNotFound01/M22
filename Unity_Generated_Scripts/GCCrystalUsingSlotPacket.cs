// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GCCrystalUsingSlotPacket : IMessage<GCCrystalUsingSlotPacket>
    {
        private static readonly MessageParser<GCCrystalUsingSlotPacket> _parser = new MessageParser<GCCrystalUsingSlotPacket>(() => new GCCrystalUsingSlotPacket());
        
        public static MessageParser<GCCrystalUsingSlotPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GCCrystalUsingSlotPacket() { OnConstruction(); }

        partial void OnConstruction();

        private TItemPos cell_;
        public TItemPos Cell
        {
            get { return cell_; }
            set { cell_ = value; }
        }

        private bool active_;
        public bool Active
        {
            get { return active_; }
            set { active_ = value; }
        }

        public GCCrystalUsingSlotPacket Clone() { return new GCCrystalUsingSlotPacket(this); }

        public GCCrystalUsingSlotPacket(GCCrystalUsingSlotPacket other) : this()
        {
            cell_ = other.cell_;
            active_ = other.active_;
        }

        public override bool Equals(object other) { return Equals(other as GCCrystalUsingSlotPacket); }
        
        public bool Equals(GCCrystalUsingSlotPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GCCrystalUsingSlotPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
