// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class CGRecvWikiPacket : IMessage<CGRecvWikiPacket>
    {
        private static readonly MessageParser<CGRecvWikiPacket> _parser = new MessageParser<CGRecvWikiPacket>(() => new CGRecvWikiPacket());
        
        public static MessageParser<CGRecvWikiPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public CGRecvWikiPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint vnum_;
        public uint Vnum
        {
            get { return vnum_; }
            set { vnum_ = value; }
        }

        private bool is_mob_;
        public bool IsMob
        {
            get { return is_mob_; }
            set { is_mob_ = value; }
        }

        private ulong ret_id_;
        public ulong RetId
        {
            get { return ret_id_; }
            set { ret_id_ = value; }
        }

        public CGRecvWikiPacket Clone() { return new CGRecvWikiPacket(this); }

        public CGRecvWikiPacket(CGRecvWikiPacket other) : this()
        {
            vnum_ = other.vnum_;
            is_mob_ = other.is_mob_;
            ret_id_ = other.ret_id_;
        }

        public override bool Equals(object other) { return Equals(other as CGRecvWikiPacket); }
        
        public bool Equals(CGRecvWikiPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(CGRecvWikiPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
