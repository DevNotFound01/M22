// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GCDeadPacket : IMessage<GCDeadPacket>
    {
        private static readonly MessageParser<GCDeadPacket> _parser = new MessageParser<GCDeadPacket>(() => new GCDeadPacket());
        
        public static MessageParser<GCDeadPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GCDeadPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint vid_;
        public uint Vid
        {
            get { return vid_; }
            set { vid_ = value; }
        }

        private bool killer_is_pc_;
        public bool KillerIsPc
        {
            get { return killer_is_pc_; }
            set { killer_is_pc_ = value; }
        }

        public GCDeadPacket Clone() { return new GCDeadPacket(this); }

        public GCDeadPacket(GCDeadPacket other) : this()
        {
            vid_ = other.vid_;
            killer_is_pc_ = other.killer_is_pc_;
        }

        public override bool Equals(object other) { return Equals(other as GCDeadPacket); }
        
        public bool Equals(GCDeadPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GCDeadPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
