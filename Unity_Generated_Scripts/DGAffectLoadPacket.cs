// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class DGAffectLoadPacket : IMessage<DGAffectLoadPacket>
    {
        private static readonly MessageParser<DGAffectLoadPacket> _parser = new MessageParser<DGAffectLoadPacket>(() => new DGAffectLoadPacket());
        
        public static MessageParser<DGAffectLoadPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public DGAffectLoadPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint pid_;
        public uint Pid
        {
            get { return pid_; }
            set { pid_ = value; }
        }

        private readonly Google.Protobuf.Collections.RepeatedField<TPacketAffectElement> affects_ = new Google.Protobuf.Collections.RepeatedField<TPacketAffectElement>();
        public Google.Protobuf.Collections.RepeatedField<TPacketAffectElement> Affects { get { return affects_; } }

        public DGAffectLoadPacket Clone() { return new DGAffectLoadPacket(this); }

        public DGAffectLoadPacket(DGAffectLoadPacket other) : this()
        {
            pid_ = other.pid_;
            affects_.Add(other.affects_);
        }

        public override bool Equals(object other) { return Equals(other as DGAffectLoadPacket); }
        
        public bool Equals(DGAffectLoadPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(DGAffectLoadPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
