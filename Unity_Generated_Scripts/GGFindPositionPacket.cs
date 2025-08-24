// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GGFindPositionPacket : IMessage<GGFindPositionPacket>
    {
        private static readonly MessageParser<GGFindPositionPacket> _parser = new MessageParser<GGFindPositionPacket>(() => new GGFindPositionPacket());
        
        public static MessageParser<GGFindPositionPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GGFindPositionPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint from_pid_;
        public uint FromPid
        {
            get { return from_pid_; }
            set { from_pid_ = value; }
        }

        private uint target_pid_;
        public uint TargetPid
        {
            get { return target_pid_; }
            set { target_pid_ = value; }
        }

        private bool is_gm_;
        public bool IsGm
        {
            get { return is_gm_; }
            set { is_gm_ = value; }
        }

        public GGFindPositionPacket Clone() { return new GGFindPositionPacket(this); }

        public GGFindPositionPacket(GGFindPositionPacket other) : this()
        {
            from_pid_ = other.from_pid_;
            target_pid_ = other.target_pid_;
            is_gm_ = other.is_gm_;
        }

        public override bool Equals(object other) { return Equals(other as GGFindPositionPacket); }
        
        public bool Equals(GGFindPositionPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GGFindPositionPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
