// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GCQuickslotSwapPacket : IMessage<GCQuickslotSwapPacket>
    {
        private static readonly MessageParser<GCQuickslotSwapPacket> _parser = new MessageParser<GCQuickslotSwapPacket>(() => new GCQuickslotSwapPacket());
        
        public static MessageParser<GCQuickslotSwapPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GCQuickslotSwapPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint pos_;
        public uint Pos
        {
            get { return pos_; }
            set { pos_ = value; }
        }

        private uint change_pos_;
        public uint ChangePos
        {
            get { return change_pos_; }
            set { change_pos_ = value; }
        }

        public GCQuickslotSwapPacket Clone() { return new GCQuickslotSwapPacket(this); }

        public GCQuickslotSwapPacket(GCQuickslotSwapPacket other) : this()
        {
            pos_ = other.pos_;
            change_pos_ = other.change_pos_;
        }

        public override bool Equals(object other) { return Equals(other as GCQuickslotSwapPacket); }
        
        public bool Equals(GCQuickslotSwapPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GCQuickslotSwapPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
